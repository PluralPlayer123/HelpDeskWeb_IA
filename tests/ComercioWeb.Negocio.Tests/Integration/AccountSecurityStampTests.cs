using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class AccountSecurityStampTests
{
    [Fact]
    public async Task UpdatePasswordAsync_CuandoCambiaLaContrasena_ActualizaSecurityStamp()
    {
        await using ComercioWebDbContext context = CrearContexto();
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await context.Database.MigrateAsync(cancellationToken);
        try
        {
            UserManager<Usuario> userManager = CrearUserManager(context);
            Usuario usuario = await CreateUsuarioAsync(userManager, cancellationToken);
            string securityStampAnterior = usuario.SecurityStamp!;
            AccountOperationResult resultado = await new AccountRepository(userManager).UpdatePasswordAsync(
                usuario,
                "CurrentTestPass123#",
                "ChangedTestPass456#",
                cancellationToken);

            Assert.True(resultado.EsExito);
            Assert.NotEqual(securityStampAnterior, usuario.SecurityStamp);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(cancellationToken);
        }
    }

    private static async Task<Usuario> CreateUsuarioAsync(
        UserManager<Usuario> userManager,
        CancellationToken cancellationToken)
    {
        var usuario = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = $"usuario-{Guid.NewGuid():N}",
            Email = $"{Guid.NewGuid():N}@example.test",
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow
        };
        IdentityResult resultado = await userManager.CreateAsync(usuario, "CurrentTestPass123#");
        Assert.True(resultado.Succeeded);
        return usuario;
    }

    private static UserManager<Usuario> CrearUserManager(ComercioWebDbContext context)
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

    private static ComercioWebDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer(ObtenerCadenaConexion())
            .Options;
        return new ComercioWebDbContext(options);
    }

    private static string ObtenerCadenaConexion()
    {
        string databaseName = $"ComercioWeb_AccountStamp_{Guid.NewGuid():N}";
        return $"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
