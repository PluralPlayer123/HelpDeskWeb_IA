using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class RolesControllerTests
{
    [Fact]
    public void Controller_ExigeRolAdministradorYPermisoDeCreacion()
    {
        AuthorizeAttribute? authorization = typeof(RolesController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault(atributo => atributo.Roles is not null);
        TienePermisoAttribute? permission = typeof(RolesController)
            .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
            .Cast<TienePermisoAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorization);
        Assert.Equal("Administrador", authorization.Roles);
        Assert.NotNull(permission);
        Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);
    }

    [Fact]
    public async Task SetRole_CuandoElServicioFalla_MuestraErrorEnTempData()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        service.SetUserRoleAsync(Arg.Any<UserRoleOperation>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fallo("ERROR", "No se puede quitar el último administrador."));
        var controller = CrearController(service);

        IActionResult result = await controller.SetRole(
            new RolUsuarioViewModel
            {
                UsuarioUrlId = System.Ulid.NewUlid(),
                Rol = "Administrador",
                Asignar = false
            },
            TestContext.Current.CancellationToken);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("No se puede quitar el último administrador.", controller.TempData["Error"]);
    }

    [Fact]
    public async Task Index_CuandoUsuarioSeleccionadoNoExiste_DevuelveNotFound()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        service.GetUsersPageAsync(Arg.Any<UsersAdministrationQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<AdministrationUserData>>.Exito(
                new PagedResult<AdministrationUserData>([], 1, 10, 0)));
        service.GetUserRolesAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>())
            .Returns(Result<UserRolesData>.Fallo("NO_ENCONTRADO", "No existe el usuario."));
        var controller = CrearController(service);

        IActionResult result = await controller.Index(
            usuarioUrlId: System.Ulid.NewUlid(),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Index_CuandoLaConsultaDeUsuariosFalla_MuestraError()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        service.GetUsersPageAsync(Arg.Any<UsersAdministrationQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<AdministrationUserData>>.Fallo("ERROR", "No fue posible consultar usuarios."));
        var controller = CrearController(service);

        IActionResult result = await controller.Index(cancellationToken: TestContext.Current.CancellationToken);

        RolUsuarioViewModel model = Assert.IsType<RolUsuarioViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("No fue posible consultar usuarios.", model.Error);
        Assert.Empty(model.Usuarios);
    }

    [Fact]
    public async Task SetRole_CuandoModelStateNoEsValido_NoLlamaServicio()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        var controller = CrearController(service);
        controller.ModelState.AddModelError(nameof(RolUsuarioViewModel.Rol), "Rol inválido.");

        IActionResult result = await controller.SetRole(
            new RolUsuarioViewModel
            {
                UsuarioUrlId = System.Ulid.NewUlid(),
                Rol = "Desconocido",
                Asignar = true
            },
            TestContext.Current.CancellationToken);

        Assert.IsType<RedirectToActionResult>(result);
        await service.DidNotReceive().SetUserRoleAsync(
            Arg.Any<UserRoleOperation>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Index_CargaPaginaYRolesDelUsuarioSeleccionado()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        var page = new PagedResult<AdministrationUserData>(
            [new AdministrationUserData(urlId, "admin@example.test", "admin")],
            1,
            10,
            1);
        service.GetUsersPageAsync(Arg.Any<UsersAdministrationQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<AdministrationUserData>>.Exito(page));
        var roles = new UserRolesData(urlId, "admin@example.test", "admin", ["Administrador"]);
        service.GetUserRolesAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<UserRolesData>.Exito(roles));
        var controller = CrearController(service);

        IActionResult result = await controller.Index(1, " admin ", urlId, TestContext.Current.CancellationToken);

        RolUsuarioViewModel model = Assert.IsType<RolUsuarioViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Equal("admin", Assert.Single(model.Usuarios).UserName);
        Assert.Contains("Administrador", Assert.IsType<UserRolesData>(model.UsuarioSeleccionado).Roles);
        await service.Received(1).GetUsersPageAsync(new UsersAdministrationQuery(1, " admin "), TestContext.Current.CancellationToken);
        await service.Received(1).GetUserRolesAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SetRole_DelegatesOperationYRedireccionaConContexto()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        service.SetUserRoleAsync(Arg.Any<UserRoleOperation>(), Arg.Any<CancellationToken>())
            .Returns(Result.Exito("Rol asignado."));
        var controller = CrearController(service);
        System.Ulid urlId = System.Ulid.NewUlid();

        IActionResult result = await controller.SetRole(
            new RolUsuarioViewModel
            {
                UsuarioUrlId = urlId,
                Rol = "Agente",
                Asignar = true,
                PageNumber = 2,
                Search = "agent"
            },
            TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(RolesController.Index), redirect.ActionName);
        Assert.Equal(2, redirect.RouteValues?["pageNumber"]);
        Assert.Equal("agent", redirect.RouteValues?["search"]);
        Assert.Equal(urlId, redirect.RouteValues?["usuarioUrlId"]);
        await service.Received(1).SetUserRoleAsync(
            new UserRoleOperation(urlId, "Agente", true),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public void SetRole_TieneValidacionAntiforgery()
    {
        var method = typeof(RolesController).GetMethod(nameof(RolesController.SetRole));

        Assert.NotNull(method);
        Assert.NotEmpty(method.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true));
        Assert.NotEmpty(method.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true));
    }

    private static RolesController CrearController(IUserAdministrationService service)
    {
        var controller = new RolesController(service);
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.TempData = new TempDataDictionary(context, Substitute.For<ITempDataProvider>());
        return controller;
    }
}
