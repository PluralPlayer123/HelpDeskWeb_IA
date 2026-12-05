using System.Security.Claims;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Security;

public sealed class AuthorizationTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public async Task AuthorizeAsync_ExigeUsuarioAutenticadoYPermiso(
        bool autenticado,
        bool tienePermiso,
        bool esperado)
    {
        ClaimsPrincipal usuario = CrearUsuario(autenticado, tienePermiso);
        AuthorizationResult resultado = await AuthorizeAsync(usuario);

        Assert.Equal(esperado, resultado.Succeeded);
    }

    [Theory]
    [InlineData("42", null, true)]
    [InlineData("7", null, false)]
    [InlineData("7", TicketAuthorization.AdministratorRole, true)]
    public async Task AuthorizeAsync_TicketPermiteAlPropietarioOAdministrador(
        string usuarioId,
        string? rol,
        bool esperado)
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.GetDetailsAsync(ticketUrlId, Arg.Any<int>(), false, Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<int>(1) == 42
                ? Result<TicketDetailsData>.Exito(new TicketDetailsData(
                    ticketUrlId, "Título", null, "Abierto", "solicitante", DateTime.UtcNow,
                    null, null, null, null, null, null))
                : Result<TicketDetailsData>.Fallo("TICKET_ACCESO_NO_AUTORIZADO", "Acceso denegado."));
        Claim[] claims = [new Claim(ClaimTypes.NameIdentifier, usuarioId)];
        if (rol is not null)
        {
            claims = [.. claims, new Claim(ClaimTypes.Role, rol)];
        }

        var usuario = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped(_ => ticketService);
        services.AddPermissionAuthorization();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAuthorizationService authorizationService = provider.GetRequiredService<IAuthorizationService>();

        AuthorizationResult resultado = await authorizationService.AuthorizeAsync(
            usuario,
            new TicketAuthorization.TicketResource(ticketUrlId),
            TicketAuthorization.Requirement);

        Assert.Equal(esperado, resultado.Succeeded);
    }

    [Fact]
    public async Task CreateAdministratorAsync_CreaUnaVezYNoModificaLaContraseñaExistente()
    {
        (UserManager<Usuario> userManager, IUserStore<Usuario> userStore, _) =
            CrearBootstrapUserManager();
        IPermissionService permissionService = CrearPermissionService();
        IdentitySeeder seeder = CrearIdentitySeeder(userManager, permissionService);

        bool creado = await seeder.CreateAdministratorAsync("TestOnlyPassword1!", TestContext.Current.CancellationToken);
        bool creadoDeNuevo = await seeder.CreateAdministratorAsync("DifferentTestPassword2!", TestContext.Current.CancellationToken);

        Assert.True(creado);
        Assert.False(creadoDeNuevo);
        await userStore.Received(1).CreateAsync(Arg.Is<Usuario>(usuario =>
            usuario.Email == "admin@ejemplo.com" && !usuario.DebeCambiarContraseña), Arg.Any<CancellationToken>());
        await permissionService.Received(2).EnsureAuthorizationDataAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void BootstrapAdminOptions_SeEnlazaDesdeConfiguracion()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{BootstrapAdminOptions.SectionName}:UserName"] = "admin@ejemplo.com",
                [$"{BootstrapAdminOptions.SectionName}:Email"] = "admin@ejemplo.com"
            })
            .Build();
        BootstrapAdminOptions options = configuration
            .GetSection(BootstrapAdminOptions.SectionName)
            .Get<BootstrapAdminOptions>()!;

        Assert.Equal("admin@ejemplo.com", options.Email);
        Assert.Equal("admin@ejemplo.com", options.UserName);
    }

    [Fact]
    public async Task GetFallbackPolicyAsync_ExigeAutenticacion()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped(_ => Substitute.For<ITicketService>());
        services.AddPermissionAuthorization();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAuthorizationPolicyProvider policyProvider = provider.GetRequiredService<IAuthorizationPolicyProvider>();

        AuthorizationPolicy? policy = await policyProvider.GetFallbackPolicyAsync();

        Assert.NotNull(policy);
        Assert.Contains(policy.Requirements, requirement => requirement is DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    public void IdentityOptions_ExigePoliticaDePasswordYBloqueoConfigurada()
    {
        var options = new IdentityOptions();
        new IdentityOptionsConfiguration().Configure(options);

        Assert.Equal(8, options.Password.RequiredLength);
        Assert.True(options.Password.RequireUppercase);
        Assert.True(options.Password.RequireLowercase);
        Assert.True(options.Password.RequireDigit);
        Assert.True(options.Password.RequireNonAlphanumeric);
        Assert.Equal(5, options.Lockout.MaxFailedAccessAttempts);
        Assert.Equal(TimeSpan.FromMinutes(15), options.Lockout.DefaultLockoutTimeSpan);
    }

    [Fact]
    public async Task CookieConfiguration_UsaDuracionesConfiguradas()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Cookie:SessionHours"] = "12",
                ["Authentication:Cookie:RememberDays"] = "30"
            })
            .Build();
        var options = new CookieAuthenticationOptions();
        new CookieConfiguration(configuration).Configure(options);

        Assert.Equal(TimeSpan.FromHours(12), options.ExpireTimeSpan);
        Assert.True(options.SlidingExpiration);
        Assert.NotNull(options.Events.OnSigningIn);

        CookieAuthenticationOptions normalOptions = CrearCookieOptions(configuration);
        DateTimeOffset antes = DateTimeOffset.UtcNow;
        var propiedades = new AuthenticationProperties();
        CookieSigningInContext normalContext = CrearSigningInContext(normalOptions, propiedades);
        await normalOptions.Events.OnSigningIn!(normalContext);
        Assert.InRange(
            propiedades.ExpiresUtc!.Value,
            antes.AddHours(12).AddSeconds(-1),
            DateTimeOffset.UtcNow.AddHours(12).AddSeconds(1));

        CookieAuthenticationOptions rememberOptions = CrearCookieOptions(configuration);
        var propiedadesPersistentes = new AuthenticationProperties { IsPersistent = true };
        CookieSigningInContext rememberContext = CrearSigningInContext(rememberOptions, propiedadesPersistentes);
        await rememberOptions.Events.OnSigningIn!(rememberContext);
        Assert.InRange(
            propiedadesPersistentes.ExpiresUtc!.Value,
            DateTimeOffset.UtcNow.AddDays(30).AddSeconds(-1),
            DateTimeOffset.UtcNow.AddDays(30).AddSeconds(1));
    }

    private static CookieAuthenticationOptions CrearCookieOptions(IConfiguration configuration)
    {
        var options = new CookieAuthenticationOptions();
        new CookieConfiguration(configuration).Configure(options);
        return options;
    }

    private static CookieSigningInContext CrearSigningInContext(
        CookieAuthenticationOptions options,
        AuthenticationProperties properties)
    {
        var scheme = new AuthenticationScheme(
            CookieAuthenticationDefaults.AuthenticationScheme,
            CookieAuthenticationDefaults.AuthenticationScheme,
            typeof(CookieAuthenticationHandler));
        return new CookieSigningInContext(
            new DefaultHttpContext(),
            scheme,
            options,
            new ClaimsPrincipal(),
            properties,
            new CookieOptions());
    }

    private static (UserManager<Usuario>, IUserStore<Usuario>, IUserRoleStore<Usuario>) CrearBootstrapUserManager()
    {
        Usuario? administrador = null;
        bool tieneRolAdministrador = false;
        IBootstrapUserStore userStore = Substitute.For<
            IBootstrapUserStore,
            IUserStore<Usuario>,
            IUserRoleStore<Usuario>>();
        IUserStore<Usuario> userStoreContract = userStore;
        userStore.FindByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(administrador));
        userStore.CreateAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                administrador = call.Arg<Usuario>();
                return Task.FromResult(IdentityResult.Success);
            });
        userStore.UpdateAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(IdentityResult.Success));
        userStore.SetPasswordHashAsync(Arg.Any<Usuario>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.CompletedTask);
        userStore.GetRolesAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult<IList<string>>(
                tieneRolAdministrador ? ["ADMINISTRADOR"] : []));
        userStore.AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                tieneRolAdministrador = true;
                return Task.CompletedTask;
            });
        UserManager<Usuario> userManager = CrearUserManager(userStore);
        return (userManager, userStoreContract, userStore);
    }

    private static IPermissionService CrearPermissionService()
    {
        IPermissionService permissionService = Substitute.For<IPermissionService>();
        permissionService.EnsureAuthorizationDataAsync(Arg.Any<CancellationToken>())
            .Returns(Result<PermissionSeedResult>.Exito(new PermissionSeedResult(0, 0, 0)));
        return permissionService;
    }

    private static IdentitySeeder CrearIdentitySeeder(
        UserManager<Usuario> userManager,
        IPermissionService permissionService)
    {
        var options = Options.Create(new BootstrapAdminOptions
        {
            UserName = "admin@ejemplo.com",
            Email = "admin@ejemplo.com"
        });
        return new IdentitySeeder(userManager, permissionService, options);
    }

    public interface IBootstrapUserStore : IUserEmailStore<Usuario>, IUserPasswordStore<Usuario>, IUserRoleStore<Usuario>
    {
    }

    private static UserManager<Usuario> CrearUserManager(IUserStore<Usuario> userStore)
    {
        IPasswordHasher<Usuario> passwordHasher = Substitute.For<IPasswordHasher<Usuario>>();
        passwordHasher.HashPassword(Arg.Any<Usuario>(), Arg.Any<string>()).Returns("password-hash");
        return new UserManager<Usuario>(
            userStore,
            Options.Create(new IdentityOptions()),
            passwordHasher,
            [],
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<Usuario>>.Instance);
    }

    [Fact]
    public void CookieConfiguration_UsaRutasDeLoginYAccesoDenegado()
    {
        IConfiguration configuration = new ConfigurationBuilder().Build();
        var options = new CookieAuthenticationOptions();
        new CookieConfiguration(configuration).Configure(options);

        Assert.Equal("/Cuenta/Login", options.LoginPath.Value);
        Assert.Equal("/AccesoDenegado/Index", options.AccessDeniedPath.Value);
    }

    [Fact]
    public async Task CreateAsync_CargaPermisosEfectivosComoClaims()
    {
        UserManager<Usuario> userManager = CrearUserManager();
        RoleManager<Rol> roleManager = CrearRoleManager();
        IPermissionService permissionService = Substitute.For<IPermissionService>();
        permissionService.GetPermissionsAsync(42, Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyCollection<string>>.Exito(["Cuenta.IniciarSesion"]));
        var factory = new PermissionClaimsPrincipalFactory(
            userManager,
            roleManager,
            Options.Create(new IdentityOptions()),
            permissionService);
        ClaimsPrincipal principal = await factory.CreateAsync(new Usuario { Id = 42, UserName = "admin" });

        Assert.Contains(principal.Claims, claim => claim.Type == TienePermisoAuthorizationHandler.ClaimType
            && claim.Value == "Cuenta.IniciarSesion");
    }

    [Fact]
    public void Index_CuandoSeAbreAccesoDenegado_DevuelveHttp403()
    {
        var httpContext = new DefaultHttpContext();
        var controller = new AccesoDenegadoController
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        IActionResult resultado = controller.Index();

        Assert.Equal(StatusCodes.Status403Forbidden, httpContext.Response.StatusCode);
        Assert.IsType<ViewResult>(resultado);
    }

    private static ClaimsPrincipal CrearUsuario(bool autenticado, bool tienePermiso)
    {
        Claim[] claims = tienePermiso
            ? [new Claim(TienePermisoAuthorizationHandler.ClaimType, "Cuenta.IniciarSesion")]
            : [];
        return new ClaimsPrincipal(new ClaimsIdentity(claims, autenticado ? "Test" : null));
    }

    private static async Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal usuario)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped(_ => Substitute.For<ITicketService>());
        services.AddPermissionAuthorization();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAuthorizationService authorizationService = provider.GetRequiredService<IAuthorizationService>();
        return await authorizationService.AuthorizeAsync(
            usuario,
            resource: null,
            $"{TienePermisoAttribute.PolicyPrefix}Cuenta.IniciarSesion");
    }

    private static UserManager<Usuario> CrearUserManager()
    {
        IUserStore<Usuario> userStore = Substitute.For<
            IUserStore<Usuario>,
            IUserRoleStore<Usuario>,
            IUserClaimStore<Usuario>>();
        ((IUserStore<Usuario>)userStore).GetUserIdAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult<string>(call.Arg<Usuario>().Id.ToString()));
        ((IUserStore<Usuario>)userStore).GetUserNameAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult(call.Arg<Usuario>().UserName));
        ((IUserRoleStore<Usuario>)userStore).GetRolesAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(new List<string>());
        ((IUserClaimStore<Usuario>)userStore).GetClaimsAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>())
            .Returns(new List<Claim>());
        return new UserManager<Usuario>(
            userStore,
            Options.Create(new IdentityOptions()),
            Substitute.For<IPasswordHasher<Usuario>>(),
            [],
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<Usuario>>.Instance);
    }

    private static RoleManager<Rol> CrearRoleManager()
    {
        return new RoleManager<Rol>(
            Substitute.For<IRoleStore<Rol>>(),
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<Rol>>.Instance);
    }
}
