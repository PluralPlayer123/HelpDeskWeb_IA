using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Categorías;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class CategoríasControllerTests
{
    [Fact]
    public void Controller_ExigeRolAdministradorYPermisoDeCreacion()
    {
        AuthorizeAttribute? authorization = typeof(CategoríasController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Where(atributo => atributo.Roles is not null)
            .SingleOrDefault();
        TienePermisoAttribute? permission = typeof(CategoríasController)
            .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
            .Cast<TienePermisoAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorization);
        Assert.Equal("Administrador", authorization.Roles);
        Assert.NotNull(permission);
        Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);
    }

    [Fact]
    public async Task Index_CuandoConsultaExitosamente_MapeaResultadosYFiltros()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        PagedResult<CategoríaData> página = new(
            [new CategoríaData(urlId, "Soporte", "Ayuda", true, 1)],
            2,
            10,
            11);
        servicio.GetPageAsync(Arg.Any<CategoríasQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<CategoríaData>>.Exito(página));
        var controller = new CategoríasController(servicio);

        IActionResult resultado = await controller.Index(2, " Soporte ", true, CancellationToken.None);

        CategoríasListViewModel modelo = Assert.IsType<CategoríasListViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal("Soporte", modelo.Categorías.Single().Nombre);
        Assert.Equal(2, modelo.PageNumber);
        Assert.Equal(" Soporte ", modelo.Search);
        Assert.True(modelo.EstaActiva);
        await servicio.Received(1).GetPageAsync(
            new CategoríasQuery(2, " Soporte ", true),
            CancellationToken.None);
    }

    [Fact]
    public async Task Edit_CuandoCategoriaNoExiste_DevuelveNotFound()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        servicio.GetByUrlIdAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>())
            .Returns(Result<CategoríaData>.Fallo("NO_ENCONTRADA", "La categoría no existe."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(System.Ulid.NewUlid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Index_CuandoServicioFalla_MuestraErrorDeConsulta()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        servicio.GetPageAsync(Arg.Any<CategoríasQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<CategoríaData>>.Fallo("ERROR", "No fue posible consultar categorías."));
        var controller = new CategoríasController(servicio);

        IActionResult resultado = await controller.Index(cancellationToken: TestContext.Current.CancellationToken);

        CategoríasListViewModel modelo = Assert.IsType<CategoríasListViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal("No fue posible consultar categorías.", modelo.Error);
        Assert.Empty(modelo.Categorías);
    }

    [Fact]
    public async Task Create_CuandoModelStateNoEsValido_NoLlamaServicio()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        var controller = new CategoríasController(servicio);
        controller.ModelState.AddModelError(nameof(CategoríaViewModel.Nombre), "El nombre es obligatorio.");
        var modelo = new CategoríaViewModel();

        IActionResult resultado = await controller.Create(modelo, CancellationToken.None);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        await servicio.DidNotReceive().CreateAsync(Arg.Any<CategoríaParameters>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoServicioExitoso_RedireccionaAlListado()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        servicio.CreateAsync(Arg.Any<CategoríaParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<CategoríaData>.Exito(new CategoríaData(System.Ulid.NewUlid(), "Soporte", null, true, 0)));
        var controller = CrearController(servicio);
        var modelo = new CategoríaViewModel { Nombre = "Soporte", Descripción = "Ayuda", Orden = 3 };

        IActionResult resultado = await controller.Create(modelo, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(CategoríasController.Index), redirect.ActionName);
        await servicio.Received(1).CreateAsync(
            new CategoríaParameters("Soporte", "Ayuda", 3),
            CancellationToken.None);
    }

    [Fact]
    public async Task Edit_CuandoServicioExitoso_RedireccionaAlListado()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.UpdateAsync(urlId, Arg.Any<CategoríaParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<CategoríaData>.Exito(new CategoríaData(urlId, "Soporte", null, true, 0)));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(
            urlId,
            new CategoríaViewModel { Nombre = "Soporte", Orden = 2 },
            CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(CategoríasController.Index), redirect.ActionName);
        await servicio.Received(1).UpdateAsync(
            urlId,
            new CategoríaParameters("Soporte", null, 2),
            CancellationToken.None);
    }

    [Fact]
    public async Task CambiarEstado_CuandoActiva_RedireccionaAlListado()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.ActivateAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(urlId, true, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(CategoríasController.Index), redirect.ActionName);
        await servicio.Received(1).ActivateAsync(urlId, CancellationToken.None);
    }

    [Fact]
    public async Task CambiarEstado_CuandoDesactiva_LlamaServicioDeDesactivacion()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.DeactivateAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(urlId, false, CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(resultado);
        await servicio.Received(1).DeactivateAsync(urlId, CancellationToken.None);
    }

    [Fact]
    public async Task CambiarEstado_CuandoServicioFalla_DevuelveNotFound()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        servicio.ActivateAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fallo("NO_ENCONTRADA", "La categoría no existe."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(
            System.Ulid.NewUlid(), true, CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task ConfirmarEstado_CuandoCategoriaExiste_MuestraConfirmacionConUrlId()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<CategoríaData>.Exito(new CategoríaData(urlId, "Soporte", null, false, 0)));
        var controller = new CategoríasController(servicio);

        IActionResult resultado = await controller.ConfirmarEstado(urlId, true, CancellationToken.None);

        var vista = Assert.IsType<ViewResult>(resultado);
        Assert.Equal("ConfirmarEstado", vista.ViewName);
        CategoríaViewModel modelo = Assert.IsType<CategoríaViewModel>(vista.Model);
        Assert.Equal(urlId, modelo.UrlId);
        Assert.True(modelo.EstaActiva);
    }

    [Fact]
    public async Task DeleteConfirmed_CuandoServicioExitoso_RedireccionaAlListado()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.DeleteAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.DeleteConfirmed(urlId, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(CategoríasController.Index), redirect.ActionName);
        await servicio.Received(1).DeleteAsync(urlId, CancellationToken.None);
    }

    [Fact]
    public void AccionesPost_TienenValidacionAntiforgery()
    {
        System.Reflection.MethodInfo[] accionesPost = typeof(CategoríasController)
            .GetMethods()
            .Where(método => método.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Length > 0)
            .ToArray();

        Assert.NotEmpty(accionesPost);
        Assert.All(accionesPost, método => Assert.NotEmpty(
            método.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true)));
    }

    private static CategoríasController CrearController(ICategoríaService servicio)
    {
        var controller = new CategoríasController(servicio);
        controller.TempData = Substitute.For<ITempDataDictionary>();
        return controller;
    }
}
