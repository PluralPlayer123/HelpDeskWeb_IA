using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class IdentityIntegrationTests
{
    [Fact]
    public async Task Identity_CuandoPersisteUsuarioRolYSeed_RechazaEmailDuplicadoSinDuplicarAutorizacion()
    {
        await using ComercioWebDbContext contexto = CrearContexto();
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await contexto.Database.MigrateAsync(cancellationToken);
        try
        {
            RoleManager<Rol> roleManager = CrearRoleManager(contexto);
            var permissionRepository = new PermissionRepository(contexto, roleManager);
            var permissionService = new PermissionService(permissionRepository);
            var userManager = CrearUserManager(contexto);
            var accountRepository = new AccountRepository(userManager);

            await permissionService.EnsureAuthorizationDataAsync(cancellationToken);
            await permissionService.EnsureAuthorizationDataAsync(cancellationToken);
            AccountOperationResult creacionSolicitante = await accountRepository.CreateSolicitanteAsync(
                "solicitante@example.test",
                "IntegrationTest1!",
                cancellationToken);
            Assert.True(creacionSolicitante.EsExito);
            Usuario solicitante = creacionSolicitante.Usuario!;

            var usuario = CrearUsuario("admin@example.test");
            IdentityResult creacion = await userManager.CreateAsync(usuario, "IntegrationTest1!");
            Assert.True(creacion.Succeeded);
            IdentityResult asignacion = await userManager.AddToRoleAsync(usuario, "Administrador");
            Assert.True(asignacion.Succeeded);
            IdentityResult correoDuplicado = await userManager.CreateAsync(
                CrearUsuario("SOLICITANTE@example.test"),
                "IntegrationTest1!");

            Assert.False(correoDuplicado.Succeeded);
            Assert.True(await userManager.IsInRoleAsync(solicitante, "Solicitante"));
            Assert.True(await userManager.IsInRoleAsync(usuario, "Administrador"));
            Assert.Equal(2, await contexto.Users.CountAsync(cancellationToken));
            Assert.Equal(3, await contexto.Roles.CountAsync(cancellationToken));
            Assert.Equal(24, await contexto.RolPermisos.CountAsync(cancellationToken));
            Assert.Equal(2, await contexto.UserRoles.CountAsync(cancellationToken));
            for (int intento = 0; intento < 5; intento++)
            {
                await userManager.AccessFailedAsync(solicitante);
            }

            Assert.True(await userManager.IsLockedOutAsync(solicitante));
        }
        finally
        {
            await contexto.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    private static Usuario CrearUsuario(string email)
    {
        return new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow
        };
    }

    private static UserManager<Usuario> CrearUserManager(ComercioWebDbContext contexto)
    {
        var store = new UserStore<Usuario, Rol, ComercioWebDbContext, int>(contexto);
        var options = new IdentityOptions();
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        return new UserManager<Usuario>(
            store,
            Options.Create(options),
            new PasswordHasher<Usuario>(),
            [new UserValidator<Usuario>()],
            [new PasswordValidator<Usuario>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            SubstituteServiceProvider(),
            NullLogger<UserManager<Usuario>>.Instance);
    }

    private static RoleManager<Rol> CrearRoleManager(ComercioWebDbContext contexto)
    {
        var store = new RoleStore<Rol, ComercioWebDbContext, int>(contexto);
        return new RoleManager<Rol>(
            store,
            [new RoleValidator<Rol>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<Rol>>.Instance);
    }

    private static IServiceProvider SubstituteServiceProvider()
    {
        return NSubstitute.Substitute.For<IServiceProvider>();
    }

    private static ComercioWebDbContext CrearContexto()
    {
        string databaseName = $"ComercioWeb_Identity_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
            .Options;
        return new ComercioWebDbContext(options);
    }
}
