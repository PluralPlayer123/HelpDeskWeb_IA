using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class CuentaControllerTests
{
    [Fact]
    public async Task Login_CuandoDebeCambiarContraseña_RedireccionaAlCambio()
    {
        IAuthenticationService authenticationService = Substitute.For<IAuthenticationService>();
        authenticationService.SignInAsync(Arg.Any<SignInParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<AuthenticationServiceResult>.Exito(new AuthenticationServiceResult(true, false)));
        var controller = CrearController(authenticationService: authenticationService);

        IActionResult resultado = await controller.Login(
            new LoginViewModel { Email = "admin@example.com", Password = "Password1!" },
            TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("CambiarContraseña", redirect.ActionName);
    }

    [Fact]
    public async Task Login_CuandoReturnUrlEsExterno_RedireccionaAlInicio()
    {
        IAuthenticationService authenticationService = Substitute.For<IAuthenticationService>();
        authenticationService.SignInAsync(Arg.Any<SignInParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<AuthenticationServiceResult>.Exito(new AuthenticationServiceResult(false, false)));
        var controller = CrearController(authenticationService: authenticationService);
        ConfigurarUrl(controller);

        IActionResult resultado = await controller.Login(
            new LoginViewModel
            {
                Email = "usuario@example.com",
                Password = "Password1!",
                ReturnUrl = "https://malicioso.example"
            },
            TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public async Task Login_CuandoCredencialesSonIncorrectas_MuestraError()
    {
        IAuthenticationService authenticationService = Substitute.For<IAuthenticationService>();
        authenticationService.SignInAsync(Arg.Any<SignInParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<AuthenticationServiceResult>.Fallo("CUENTA_CREDENCIALES_INVALIDAS", "Credenciales inválidas."));
        var controller = CrearController(authenticationService: authenticationService);

        IActionResult resultado = await controller.Login(
            new LoginViewModel { Email = "usuario@example.com", Password = "Password1!" },
            TestContext.Current.CancellationToken);

        Assert.IsType<ViewResult>(resultado);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, error => error.ErrorMessage == "Credenciales inválidas.");
    }

    [Fact]
    public async Task RecuperarContraseña_EnDevelopment_EntregaTokenEnVistaDeRestablecimiento()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.RequestPasswordResetAsync("usuario@example.com", Arg.Any<CancellationToken>())
            .Returns(Result<PasswordResetRequestResult>.Exito(
                new PasswordResetRequestResult("usuario@example.com", "token-de-prueba")));
        var controller = CrearController(accountService: accountService, development: true);

        IActionResult resultado = await controller.RecuperarContraseña(
            new RecuperarContraseñaViewModel { Email = "usuario@example.com" },
            TestContext.Current.CancellationToken);

        var view = Assert.IsType<ViewResult>(resultado);
        Assert.Equal("RestablecerContraseña", view.ViewName);
        Assert.Equal("token-de-prueba", Assert.IsType<RecuperarContraseñaViewModel>(view.Model).Token);
    }

    [Fact]
    public async Task RecuperarContraseña_FueraDeDevelopment_NoExponeToken()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.RequestPasswordResetAsync("usuario@example.com", Arg.Any<CancellationToken>())
            .Returns(Result<PasswordResetRequestResult>.Exito(
                new PasswordResetRequestResult("usuario@example.com", "token-secreto-de-prueba")));
        var controller = CrearController(accountService: accountService);

        IActionResult resultado = await controller.RecuperarContraseña(
            new RecuperarContraseñaViewModel { Email = "usuario@example.com" },
            TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Login", redirect.ActionName);
        Assert.DoesNotContain("token", string.Join(" ", controller.TempData.Values));
    }

    [Fact]
    public void RestablecerContraseña_FueraDeDevelopment_RedireccionaASolicitud()
    {
        var controller = CrearController(development: false);

        IActionResult resultado = controller.RestablecerContraseña("usuario@example.com", "token");

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("RecuperarContraseña", redirect.ActionName);
    }

    private static CuentaController CrearController(
        IAuthenticationService? authenticationService = null,
        IAccountService? accountService = null,
        bool development = false)
    {
        IWebHostEnvironment environment = Substitute.For<IWebHostEnvironment>();
        environment.EnvironmentName.Returns(development ? "Development" : "Production");
        var controller = new CuentaController(
            authenticationService ?? Substitute.For<IAuthenticationService>(),
            accountService ?? Substitute.For<IAccountService>(),
            Substitute.For<IUsuarioActual>(),
            environment)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            TempData = new TempDataDictionary(new DefaultHttpContext(), Substitute.For<ITempDataProvider>())
        };
        return controller;
    }

    private static void ConfigurarUrl(CuentaController controller)
    {
        controller.Url = Substitute.For<IUrlHelper>();
        controller.Url.IsLocalUrl(Arg.Any<string>()).Returns(false);
    }
}