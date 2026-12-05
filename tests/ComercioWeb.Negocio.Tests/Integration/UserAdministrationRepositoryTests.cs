using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class UserAdministrationRepositoryTests
{
    [Fact]
    public async Task SetUserRoleAsync_AgregaRolSinReemplazarOtrosYEsIdempotente()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using ComercioWebDbContext context = CreateContext();
        await context.Database.MigrateAsync(cancellationToken);
        try
        {
            PermissionRepository permissionRepository = new(context, CreateRoleManager(context));
            await permissionRepository.EnsureAuthorizationDataAsync(
                Permisos.Todos.Select(permiso => new PermissionSeedItem(
                    permiso.Nombre,
                    permiso.Descripcion,
                    permiso.Modulo)).ToArray(),
                cancellationToken);
            Usuario usuario = CrearUsuario(System.Ulid.NewUlid(), "solicitante@example.test", "solicitante");
            context.Users.Add(usuario);
            await context.SaveChangesAsync(cancellationToken);
            UserManager<Usuario> userManager = CreateUserManager(context);
            Assert.True((await userManager.AddToRoleAsync(usuario, "Solicitante")).Succeeded);
            var repository = new UserAdministrationRepository(userManager, context);
            string? securityStamp = usuario.SecurityStamp;
            var operation = new UserRoleOperation(usuario.UrlId, "Agente", true);

            UserRoleOperationResult primera = await repository.SetUserRoleAsync(operation, cancellationToken);
            UserRoleOperationResult repetida = await repository.SetUserRoleAsync(operation, cancellationToken);

            Assert.True(primera.EsExito);
            Assert.True(repetida.EsExito);
            Assert.True(await userManager.IsInRoleAsync(usuario, "Solicitante"));
            Assert.True(await userManager.IsInRoleAsync(usuario, "Agente"));
            Assert.Equal(securityStamp, usuario.SecurityStamp);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task SetUserRoleAsync_ConcurrentementeNoQuitaElUltimoAdministradorNiCambiaSecurityStamp()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        string databaseName = $"ComercioWeb_UserAdministration_{Guid.NewGuid():N}";
        System.Ulid primerUrlId = System.Ulid.NewUlid();
        System.Ulid segundoUrlId = System.Ulid.NewUlid();
        await using (ComercioWebDbContext context = CreateContext(databaseName))
        {
            await context.Database.MigrateAsync(cancellationToken);
            PermissionRepository permissionRepository = new(context, CreateRoleManager(context));
            await permissionRepository.EnsureAuthorizationDataAsync(
                Permisos.Todos.Select(permiso => new PermissionSeedItem(
                    permiso.Nombre,
                    permiso.Descripcion,
                    permiso.Modulo)).ToArray(),
                cancellationToken);
            context.Users.AddRange(
                CrearUsuario(primerUrlId, "admin1@example.test", "admin1"),
                CrearUsuario(segundoUrlId, "admin2@example.test", "admin2"));
            await context.SaveChangesAsync(cancellationToken);
            Rol administrador = await context.Roles.SingleAsync(rol => rol.Name == "Administrador", cancellationToken);
            Rol agente = await context.Roles.SingleAsync(rol => rol.Name == "Agente", cancellationToken);
            Usuario primerUsuario = await context.Users.SingleAsync(usuario => usuario.UrlId == primerUrlId, cancellationToken);
            Usuario segundoUsuario = await context.Users.SingleAsync(usuario => usuario.UrlId == segundoUrlId, cancellationToken);
            context.UserRoles.AddRange(
                new IdentityUserRole<int> { UserId = primerUsuario.Id, RoleId = administrador.Id },
                new IdentityUserRole<int> { UserId = segundoUsuario.Id, RoleId = administrador.Id },
                new IdentityUserRole<int> { UserId = primerUsuario.Id, RoleId = agente.Id },
                new IdentityUserRole<int> { UserId = segundoUsuario.Id, RoleId = agente.Id });
            await context.SaveChangesAsync(cancellationToken);
        }

        try
        {
            Task<UserRoleOperationResult> primeraOperacion = SetRoleAsync(databaseName, primerUrlId, cancellationToken);
            Task<UserRoleOperationResult> segundaOperacion = SetRoleAsync(databaseName, segundoUrlId, cancellationToken);
            UserRoleOperationResult[] resultados = await Task.WhenAll(primeraOperacion, segundaOperacion);

            Assert.Single(resultados, resultado => resultado.EsExito);
            Assert.Single(resultados, resultado => resultado.Error == ComercioWeb.Negocio.Common.CodigosError.UltimoAdministrador);

            System.Ulid usuarioRemovidoUrlId;
            await using (ComercioWebDbContext context = CreateContext(databaseName))
            {
                Usuario primerUsuario = await context.Users.SingleAsync(usuario => usuario.UrlId == primerUrlId, cancellationToken);
                Usuario segundoUsuario = await context.Users.SingleAsync(usuario => usuario.UrlId == segundoUrlId, cancellationToken);
                int usuarioAdministradorId = await context.UserRoles
                    .Where(asignacion => asignacion.RoleId == context.Roles
                        .Where(rol => rol.Name == "Administrador")
                        .Select(rol => rol.Id)
                        .Single())
                    .Select(asignacion => asignacion.UserId)
                    .SingleAsync(cancellationToken);
                usuarioRemovidoUrlId = usuarioAdministradorId == primerUsuario.Id ? segundoUrlId : primerUrlId;
                Assert.Equal("stamp-admin1", primerUsuario.SecurityStamp);
                Assert.Equal("stamp-admin2", segundoUsuario.SecurityStamp);
                Rol agente = await context.Roles.SingleAsync(rol => rol.Name == "Agente", cancellationToken);
                Assert.Equal(2, await context.UserRoles.CountAsync(
                    asignacion => asignacion.RoleId == agente.Id,
                    cancellationToken));
                PermissionService permissionService = new(
                    new PermissionRepository(context, CreateRoleManager(context)));
                int usuarioRemovidoId = usuarioAdministradorId == primerUsuario.Id ? segundoUsuario.Id : primerUsuario.Id;
                ComercioWeb.Negocio.Common.Result<IReadOnlyCollection<string>> resultadoPermisos =
                    await permissionService.GetPermissionsAsync(usuarioRemovidoId, cancellationToken);
                IReadOnlyCollection<string> permisosAlIniciarSesion = resultadoPermisos.Valor!;
                Assert.Contains(ComercioWeb.Entidades.Security.Permisos.IniciarSesion, permisosAlIniciarSesion);
                Assert.DoesNotContain(ComercioWeb.Entidades.Security.Permisos.CrearUsuario, permisosAlIniciarSesion);
            }

            UserRoleOperationResult repetida = await SetRoleAsync(databaseName, usuarioRemovidoUrlId, cancellationToken);
            Assert.True(repetida.EsExito);
        }
        finally
        {
            await using ComercioWebDbContext context = CreateContext(databaseName);
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task GetUsersPageAsync_PaginaYBuscaIncluyenAdministradorYProyectanCamposMinimos()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using ComercioWebDbContext context = CreateContext();
        await context.Database.MigrateAsync(cancellationToken);
        try
        {
            context.Roles.Add(new Rol
            {
                Name = "Administrador",
                NormalizedName = "ADMINISTRADOR",
                UrlId = System.Ulid.NewUlid(),
                EstaEliminado = false
            });
            context.Users.AddRange(Enumerable.Range(1, 12).Select(numero => new Usuario
            {
                UrlId = System.Ulid.NewUlid(),
                UserName = numero == 12 ? "Administrador" : $"usuario{numero:D2}",
                NormalizedUserName = numero == 12 ? "ADMINISTRADOR" : $"USUARIO{numero:D2}",
                Email = numero == 12 ? "admin@example.test" : $"usuario{numero:D2}@example.test",
                NormalizedEmail = numero == 12 ? "ADMIN@EXAMPLE.TEST" : $"USUARIO{numero:D2}@EXAMPLE.TEST",
                SecurityStamp = Guid.NewGuid().ToString(),
                EstaEliminado = false
            }));
            await context.SaveChangesAsync(cancellationToken);
            UserManager<Usuario> userManager = CreateUserManager(context);
            Usuario administradorUsuario = await context.Users.SingleOrDefaultAsync(
                usuario => usuario.Email == "admin@example.test",
                cancellationToken)
                ?? throw new InvalidOperationException("No se encontró el usuario administrador de prueba.");
            IdentityResult asignacionRol = await userManager.AddToRoleAsync(administradorUsuario, "Administrador");
            Assert.True(asignacionRol.Succeeded);
            var repository = new UserAdministrationRepository(userManager, context);

            ComercioWeb.Negocio.Common.PagedResult<AdministrationUserData> primera = await repository.GetUsersPageAsync(
                new UsersAdministrationQuery(1),
                10,
                cancellationToken);
            ComercioWeb.Negocio.Common.PagedResult<AdministrationUserData> segunda = await repository.GetUsersPageAsync(
                new UsersAdministrationQuery(2),
                10,
                cancellationToken);
            ComercioWeb.Negocio.Common.PagedResult<AdministrationUserData> busqueda = await repository.GetUsersPageAsync(
                new UsersAdministrationQuery(1, " ADMIN@EXAMPLE.TEST "),
                10,
                cancellationToken);

            Assert.Equal(12, primera.TotalCount);
            Assert.Equal(10, primera.Items.Count);
            Assert.Equal(2, segunda.Items.Count);
            AdministrationUserData administrador = Assert.Single(busqueda.Items);
            Assert.Equal("admin@example.test", administrador.Email);
            Assert.Equal("Administrador", administrador.UserName);
            Assert.Equal(1, busqueda.TotalCount);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task GetAdministrationDataAsync_CombinaPermisosDirectosYHeredadosSinDuplicados()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using ComercioWebDbContext context = CreateContext();
        await context.Database.MigrateAsync(cancellationToken);
        try
        {
            RoleManager<Rol> roleManager = CreateRoleManager(context);
            var repository = new PermissionRepository(context, roleManager);
            await repository.EnsureAuthorizationDataAsync(
                Permisos.Todos.Select(permiso => new PermissionSeedItem(
                    permiso.Nombre,
                    permiso.Descripcion,
                    permiso.Modulo)).ToArray(),
                cancellationToken);

            System.Ulid urlId = System.Ulid.NewUlid();
            Usuario usuario = CrearUsuario(urlId, "agente@example.test", "agente");
            context.Users.Add(usuario);
            await context.SaveChangesAsync(cancellationToken);
            Assert.True((await CreateUserManager(context).AddToRoleAsync(usuario, "Agente")).Succeeded);
            Permiso permisoHeredadoYDirecto = await context.Permisos.SingleAsync(
                permiso => permiso.Nombre == Permisos.CambiarContraseña,
                cancellationToken);
            Permiso permisoDirecto = await context.Permisos.SingleAsync(
                permiso => permiso.Nombre == Permisos.CrearUsuario,
                cancellationToken);
            context.UsuarioPermisos.AddRange(
                new UsuarioPermiso { UsuarioId = usuario.Id, PermisoId = permisoHeredadoYDirecto.Id },
                new UsuarioPermiso { UsuarioId = usuario.Id, PermisoId = permisoDirecto.Id });
            await context.SaveChangesAsync(cancellationToken);

            PermissionAdministrationData data = await repository.GetAdministrationDataAsync(urlId, cancellationToken);

            Assert.Equal(Permisos.Todos.Count, data.Permisos.Count);
            Assert.Contains(data.Roles, role => role.Nombre == "Agente" && role.Permisos.Count > 0);
            UserPermissionData selectedUser = Assert.IsType<UserPermissionData>(data.Usuario);
            Assert.Equal("agente", selectedUser.NombreUsuario);
            UserPermissionItem inheritedAndDirect = Assert.Single(
                selectedUser.Permisos,
                permission => permission.Nombre == Permisos.CambiarContraseña);
            Assert.True(inheritedAndDirect.EsDirecto);
            Assert.Equal(["Agente"], inheritedAndDirect.Roles);
            UserPermissionItem onlyDirect = Assert.Single(
                selectedUser.Permisos,
                permission => permission.Nombre == Permisos.CrearUsuario);
            Assert.True(onlyDirect.EsDirecto);
            Assert.Empty(onlyDirect.Roles);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    [Fact]
    public async Task CreateAsync_CreaCuentaConRolPermitidoYCambioObligatorio()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using ComercioWebDbContext context = CreateContext();
        await context.Database.MigrateAsync(cancellationToken);
        try
        {
            RoleManager<Rol> roleManager = CreateRoleManager(context);
            PermissionRepository permissionRepository = new(context, roleManager);
            await permissionRepository.EnsureAuthorizationDataAsync(
                Permisos.Todos.Select(permiso => new PermissionSeedItem(
                    permiso.Nombre,
                    permiso.Descripcion,
                    permiso.Modulo)).ToArray(),
                cancellationToken);
            UserManager<Usuario> userManager = CreateUserManager(context);
            var repository = new UserAdministrationRepository(userManager, context);

            UserAdministrationOperationResult result = await repository.CreateAsync(
                "agente@example.test",
                "InitialPassword1!",
                "Agente",
                cancellationToken);

            Assert.True(result.EsExito);
            Assert.NotNull(result.Usuario);
            Assert.True(result.Usuario.DebeCambiarContraseña);
            Assert.True(await userManager.IsInRoleAsync(result.Usuario, "Agente"));
            Assert.False(await userManager.IsInRoleAsync(result.Usuario, "Administrador"));
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    private static UserManager<Usuario> CreateUserManager(ComercioWebDbContext context)
    {
        var store = new UserStore<Usuario, Rol, ComercioWebDbContext, int>(context);
        return new UserManager<Usuario>(
            store,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<Usuario>(),
            [new UserValidator<Usuario>()],
            [new PasswordValidator<Usuario>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<Usuario>>.Instance);
    }

    private static RoleManager<Rol> CreateRoleManager(ComercioWebDbContext context)
    {
        return new RoleManager<Rol>(
            new RoleStore<Rol, ComercioWebDbContext, int>(context),
            [new RoleValidator<Rol>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<Rol>>.Instance);
    }

    private static async Task<UserRoleOperationResult> SetRoleAsync(
        string databaseName,
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken)
    {
        await using ComercioWebDbContext context = CreateContext(databaseName);
        var repository = new UserAdministrationRepository(CreateUserManager(context), context);
        return await repository.SetUserRoleAsync(
            new UserRoleOperation(usuarioUrlId, "Administrador", false),
            cancellationToken);
    }

    private static Usuario CrearUsuario(System.Ulid urlId, string email, string nombreUsuario)
    {
        return new Usuario
        {
            UrlId = urlId,
            UserName = nombreUsuario,
            NormalizedUserName = nombreUsuario.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            SecurityStamp = $"stamp-{nombreUsuario}",
            EstaEliminado = false
        };
    }

    private static ComercioWebDbContext CreateContext(string? databaseName = null)
    {
        databaseName ??= $"ComercioWeb_UserAdministration_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
            .Options;
        return new ComercioWebDbContext(options);
    }
}
