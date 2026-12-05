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
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class AuthorizationSeedTests
{
    [Fact]
    public async Task EnsureAuthorizationDataAsync_CuandoSeEjecutaVariasVeces_NoDuplicaDatos()
    {
        await using AuthorizationTestEnvironment environment = await AuthorizationTestEnvironment.CreateAsync();
        PermissionSeedResult primeraEjecucion = (await environment.PermissionService
            .EnsureAuthorizationDataAsync(TestContext.Current.CancellationToken)).Valor!;
        PermissionSeedResult segundaEjecucion = (await environment.PermissionService
            .EnsureAuthorizationDataAsync(TestContext.Current.CancellationToken)).Valor!;

        Assert.Equal(new PermissionSeedResult(3, 11, 24), primeraEjecucion);
        Assert.Equal(new PermissionSeedResult(0, 0, 0), segundaEjecucion);
        Assert.Equal(3, await environment.Context.Roles.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(11, await environment.Context.Permisos.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(24, await environment.Context.RolPermisos.CountAsync(TestContext.Current.CancellationToken));
        List<int> permisosPorRol = await environment.Context.RolPermisos
            .GroupBy(rolPermiso => rolPermiso.RolId)
            .Select(grupo => grupo.Count())
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal([7, 7, 10], permisosPorRol.Order().ToArray());
        int permisosRegistroAsignados = await environment.Context.RolPermisos
            .Join(environment.Context.Permisos, rolPermiso => rolPermiso.PermisoId, permiso => permiso.Id, (_, permiso) => permiso)
            .CountAsync(permiso => permiso.Nombre == Permisos.RegistrarCuenta, TestContext.Current.CancellationToken);
        Assert.Equal(0, permisosRegistroAsignados);
        int permisosCreacionUsuarioAsignados = await environment.Context.RolPermisos
            .Join(environment.Context.Roles, rolPermiso => rolPermiso.RolId, rol => rol.Id, (rolPermiso, rol) => new { rolPermiso, rol })
            .Join(environment.Context.Permisos, item => item.rolPermiso.PermisoId, permiso => permiso.Id, (item, permiso) => new { item.rol, permiso })
            .CountAsync(item => item.permiso.Nombre == Permisos.CrearUsuario && item.rol.Name == "Administrador",
                TestContext.Current.CancellationToken);
        Assert.Equal(1, permisosCreacionUsuarioAsignados);
        int permisosCreacionUsuarioParaOtrosRoles = await environment.Context.RolPermisos
            .Join(environment.Context.Roles, rolPermiso => rolPermiso.RolId, rol => rol.Id, (rolPermiso, rol) => new { rolPermiso, rol })
            .Join(environment.Context.Permisos, item => item.rolPermiso.PermisoId, permiso => permiso.Id, (item, permiso) => new { item.rol, permiso })
            .CountAsync(item => item.permiso.Nombre == Permisos.CrearUsuario && item.rol.Name != "Administrador",
                TestContext.Current.CancellationToken);
        Assert.Equal(0, permisosCreacionUsuarioParaOtrosRoles);

        string[] permisosComunes = [Permisos.Tickets.Ver, Permisos.Tickets.Crear, Permisos.Tickets.Detalle];
        string[] rolesConPermisosComunes = ["Solicitante", "Agente", "Administrador"];
        foreach (string permiso in permisosComunes)
        {
            foreach (string rolEsperado in rolesConPermisosComunes)
            {
                int asignaciones = await environment.Context.RolPermisos
                    .Join(environment.Context.Roles, rolPermiso => rolPermiso.RolId, rol => rol.Id,
                        (rolPermiso, rol) => new { rolPermiso, rol })
                    .Join(environment.Context.Permisos, item => item.rolPermiso.PermisoId, permisoEntidad => permisoEntidad.Id,
                        (item, permisoEntidad) => new { item.rol, permisoEntidad })
                    .CountAsync(item => item.permisoEntidad.Nombre == permiso && item.rol.Name == rolEsperado,
                        TestContext.Current.CancellationToken);
                Assert.Equal(1, asignaciones);
            }
        }

        string[] permisosAdministrativos = [Permisos.Tickets.Editar, Permisos.Tickets.Eliminar];
        foreach (string permiso in permisosAdministrativos)
        {
            int asignacionesAdministrador = await environment.Context.RolPermisos
                .Join(environment.Context.Roles, rolPermiso => rolPermiso.RolId, rol => rol.Id,
                    (rolPermiso, rol) => new { rolPermiso, rol })
                .Join(environment.Context.Permisos, item => item.rolPermiso.PermisoId, permisoEntidad => permisoEntidad.Id,
                    (item, permisoEntidad) => new { item.rol, permisoEntidad })
                .CountAsync(item => item.permisoEntidad.Nombre == permiso && item.rol.Name == "Administrador",
                    TestContext.Current.CancellationToken);
            int asignacionesOtrosRoles = await environment.Context.RolPermisos
                .Join(environment.Context.Roles, rolPermiso => rolPermiso.RolId, rol => rol.Id,
                    (rolPermiso, rol) => new { rolPermiso, rol })
                .Join(environment.Context.Permisos, item => item.rolPermiso.PermisoId, permisoEntidad => permisoEntidad.Id,
                    (item, permisoEntidad) => new { item.rol, permisoEntidad })
                .CountAsync(item => item.permisoEntidad.Nombre == permiso && item.rol.Name != "Administrador",
                    TestContext.Current.CancellationToken);
            Assert.Equal(1, asignacionesAdministrador);
            Assert.Equal(0, asignacionesOtrosRoles);
        }
    }

    [Fact]
    public async Task HasPermissionAsync_CuandoPermisoEsHeredadoODirecto_AutorizaYLosAcumula()
    {
        await using AuthorizationTestEnvironment environment = await AuthorizationTestEnvironment.CreateAsync();
        await environment.PermissionService.EnsureAuthorizationDataAsync(TestContext.Current.CancellationToken);
        Usuario usuario = await environment.CreateUsuarioAsync();
        await environment.AssignRoleAsync(usuario, "Solicitante");

        Assert.True((await environment.PermissionService.HasPermissionAsync(
            usuario.Id,
            Permisos.IniciarSesion,
            TestContext.Current.CancellationToken)).Valor);
        Assert.False((await environment.PermissionService.HasPermissionAsync(
            usuario.Id,
            Permisos.RegistrarCuenta,
            TestContext.Current.CancellationToken)).Valor);
        await environment.AddPermissionDirectoAsync(usuario.Id, Permisos.RegistrarCuenta);
        Assert.True((await environment.PermissionService.HasPermissionAsync(
            usuario.Id,
            Permisos.RegistrarCuenta,
            TestContext.Current.CancellationToken)).Valor);
        Assert.False((await environment.PermissionService.HasPermissionAsync(
            usuario.Id,
            "Cuenta.NoExiste",
            TestContext.Current.CancellationToken)).Valor);
    }

    [Fact]
    public async Task EnsureAuthorizationDataAsync_CuandoCambiaPermisoDeRol_ActualizaSecurityStamp()
    {
        await using AuthorizationTestEnvironment environment = await AuthorizationTestEnvironment.CreateAsync();
        await environment.PermissionService.EnsureAuthorizationDataAsync(TestContext.Current.CancellationToken);
        Usuario usuario = await environment.CreateUsuarioAsync();
        await environment.AssignRoleAsync(usuario, "Solicitante");
        string securityStampAnterior = usuario.SecurityStamp!;
        PermissionSeedItem permisoNuevo = new("Cuenta.Prueba", "Permiso de prueba.", "Cuenta");
        PermissionSeedItem[] permisos = Permisos.Todos
            .Select(permiso => new PermissionSeedItem(permiso.Nombre, permiso.Descripcion, permiso.Modulo))
            .Append(permisoNuevo)
            .ToArray();

        await environment.PermissionRepository.EnsureAuthorizationDataAsync(
            permisos,
            TestContext.Current.CancellationToken);
        await environment.Context.Entry(usuario).ReloadAsync(TestContext.Current.CancellationToken);

        Assert.NotEqual(securityStampAnterior, usuario.SecurityStamp);
    }

    private sealed class AuthorizationTestEnvironment : IAsyncDisposable
    {
        private readonly RoleManager<Rol> _roleManager;
        private readonly PermissionRepository _permissionRepository;

        private AuthorizationTestEnvironment(ComercioWebDbContext context)
        {
            Context = context;
            _roleManager = CreateRoleManager(context);
            _permissionRepository = new PermissionRepository(context, _roleManager);
            PermissionService = new PermissionService(_permissionRepository);
        }

        public ComercioWebDbContext Context { get; }

        public IPermissionService PermissionService { get; }

        public IPermissionRepository PermissionRepository => _permissionRepository;

        public static async Task<AuthorizationTestEnvironment> CreateAsync()
        {
            ComercioWebDbContext context = CreateContext();
            var environment = new AuthorizationTestEnvironment(context);
            await environment.Context.Database.MigrateAsync(TestContext.Current.CancellationToken);
            return environment;
        }

        public async Task<Usuario> CreateUsuarioAsync()
        {
            var usuario = new Usuario
            {
                UrlId = System.Ulid.NewUlid(),
                UserName = $"usuario-{Guid.NewGuid():N}",
                Email = $"{Guid.NewGuid():N}@example.test",
                FechaCreacion = DateTime.UtcNow,
                FechaModificacion = DateTime.UtcNow,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            Context.Users.Add(usuario);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            return usuario;
        }

        public async Task AssignRoleAsync(Usuario usuario, string nombreRol)
        {
            Rol rol = await Context.Roles.SingleAsync(
                item => item.Name == nombreRol,
                TestContext.Current.CancellationToken);
            Context.UserRoles.Add(new IdentityUserRole<int> { UserId = usuario.Id, RoleId = rol.Id });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        public async Task AddPermissionDirectoAsync(int usuarioId, string nombrePermiso)
        {
            Permiso permiso = await Context.Permisos.SingleAsync(
                item => item.Nombre == nombrePermiso,
                TestContext.Current.CancellationToken);
            Context.UsuarioPermisos.Add(new UsuarioPermiso
            {
                UsuarioId = usuarioId,
                PermisoId = permiso.Id
            });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.Database.EnsureDeletedAsync(TestContext.Current.CancellationToken);
            _roleManager.Dispose();
            await Context.DisposeAsync();
        }

        private static ComercioWebDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
                .UseSqlServer(CreateConnectionString())
                .Options;
            return new ComercioWebDbContext(options);
        }

        private static RoleManager<Rol> CreateRoleManager(ComercioWebDbContext context)
        {
            var store = new RoleStore<Rol, ComercioWebDbContext, int>(context);
            return new RoleManager<Rol>(
                store,
                [new RoleValidator<Rol>()],
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                NullLogger<RoleManager<Rol>>.Instance);
        }

        private static string CreateConnectionString()
        {
            string databaseName = $"ComercioWeb_Authorization_{Guid.NewGuid():N}";
            return $"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        }
    }
}
