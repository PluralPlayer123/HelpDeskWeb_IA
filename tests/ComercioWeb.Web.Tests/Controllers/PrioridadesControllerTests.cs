using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Prioridades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class PrioridadesControllerTests
{
    [Fact]
    public void Controller_ExigeRolAdministradorYPermisoDeCreacion()
    {
        AuthorizeAttribute? authorization = typeof(PrioridadesController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault(atributo => atributo.Roles is not null);
        TienePermisoAttribute? permission = typeof(PrioridadesController)
            .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
            .Cast<TienePermisoAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorization);
        Assert.Equal("Administrador", authorization.Roles);
        Assert.NotNull(permission);
        Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);
    }

    [Fact]
    public async Task Index_CuandoConsultaExitosamente_MapeaResultadosYFiltro()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        PagedResult<PrioridadData> página = new(
            [new PrioridadData(urlId, "mEdIa", null, true, 1)],
            2,
            10,
            11);
        servicio.GetPageAsync(Arg.Any<PrioridadesQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<PrioridadData>>.Exito(página));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Index(2, true, TestContext.Current.CancellationToken);

        PrioridadesListViewModel modelo = Assert.IsType<PrioridadesListViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        PrioridadViewModel prioridad = Assert.Single(modelo.Prioridades);
        Assert.Equal(urlId, prioridad.UrlId);
        Assert.True(prioridad.EstaProtegida);
        Assert.True(modelo.EstaActiva);
        await servicio.Received(1).GetPageAsync(
            new PrioridadesQuery(2, true),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Index_CuandoServicioFalla_MuestraError()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        servicio.GetPageAsync(Arg.Any<PrioridadesQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<PrioridadData>>.Fallo("ERROR", "No fue posible consultar prioridades."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Index(cancellationToken: TestContext.Current.CancellationToken);

        PrioridadesListViewModel modelo = Assert.IsType<PrioridadesListViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal("No fue posible consultar prioridades.", modelo.Error);
        Assert.Empty(modelo.Prioridades);
    }

    [Fact]
    public async Task Create_CuandoModelStateNoEsValido_NoLlamaServicio()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        var controller = CrearController(servicio);
        controller.ModelState.AddModelError(nameof(PrioridadViewModel.Nombre), "El nombre es obligatorio.");
        var modelo = new PrioridadViewModel();

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        await servicio.DidNotReceive().CreateAsync(Arg.Any<PrioridadParameters>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoServicioExitoso_RedireccionaAlListado()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        servicio.CreateAsync(Arg.Any<PrioridadParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Exito(new PrioridadData(System.Ulid.NewUlid(), "Alta", null, true, 2)));
        var controller = CrearController(servicio);
        var modelo = new PrioridadViewModel { Nombre = "Alta", Descripción = "Soporte", Orden = 2 };

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(PrioridadesController.Index), redirect.ActionName);
        await servicio.Received(1).CreateAsync(
            new PrioridadParameters("Alta", "Soporte", 2),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Edit_CuandoPrioridadEsMedia_MuestraProteccion()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Exito(new PrioridadData(urlId, "Media", null, true, 0)));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(urlId, TestContext.Current.CancellationToken);

        PrioridadViewModel modelo = Assert.IsType<PrioridadViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.True(modelo.EstaProtegida);
    }

    [Fact]
    public async Task Edit_CuandoServicioExitoso_RedireccionaAlListado()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.UpdateAsync(urlId, Arg.Any<PrioridadParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Exito(new PrioridadData(urlId, "Alta", null, true, 2)));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(
            urlId,
            new PrioridadViewModel { Nombre = "Alta", Orden = 2 },
            TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(PrioridadesController.Index), redirect.ActionName);
        await servicio.Received(1).UpdateAsync(
            urlId,
            new PrioridadParameters("Alta", null, 2),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Edit_CuandoServicioProtegeMedia_MuestraErrorSinActualizar()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.UpdateAsync(urlId, Arg.Any<PrioridadParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Fallo(CodigosError.PrioridadMediaProtegida, "La prioridad Media está protegida."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(
            urlId,
            new PrioridadViewModel { Nombre = "Media editada" },
            TestContext.Current.CancellationToken);

        PrioridadViewModel modelo = Assert.IsType<PrioridadViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.True(modelo.EstaProtegida);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, error => error.ErrorMessage == "La prioridad Media está protegida.");
    }

    [Fact]
    public async Task Edit_CuandoPrioridadNoExiste_DevuelveNotFound()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        servicio.GetByUrlIdAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Fallo("NO_ENCONTRADA", "La prioridad no existe."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Edit(System.Ulid.NewUlid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task CambiarEstado_CuandoActiva_RedireccionaAlListado()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.ActivateAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(urlId, true, TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(PrioridadesController.Index), redirect.ActionName);
        await servicio.Received(1).ActivateAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CambiarEstado_CuandoDesactiva_LlamaServicioDeDesactivacion()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.DeactivateAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(urlId, false, CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(resultado);
        await servicio.Received(1).DeactivateAsync(urlId, CancellationToken.None);
    }

    [Fact]
    public async Task CambiarEstado_CuandoServicioRechazaLaOperacion_MuestraErrorEnListado()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.DeactivateAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result.Fallo(CodigosError.PrioridadMediaProtegida, "La prioridad Media está protegida."));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.CambiarEstado(urlId, false, TestContext.Current.CancellationToken);

        Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("La prioridad Media está protegida.", controller.TempData["Error"]);
    }

    [Fact]
    public async Task Delete_CuandoPrioridadEsMedia_MuestraProteccion()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<PrioridadData>.Exito(new PrioridadData(urlId, "Media", null, true, 0)));
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.Delete(urlId, TestContext.Current.CancellationToken);

        PrioridadViewModel modelo = Assert.IsType<PrioridadViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.True(modelo.EstaProtegida);
    }

    [Fact]
    public async Task DeleteConfirmed_CuandoServicioExitoso_RedireccionaAlListado()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        servicio.DeleteAsync(urlId, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(servicio);

        IActionResult resultado = await controller.DeleteConfirmed(urlId, TestContext.Current.CancellationToken);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(PrioridadesController.Index), redirect.ActionName);
        await servicio.Received(1).DeleteAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public void AccionesPost_TienenValidacionAntiforgery()
    {
        System.Reflection.MethodInfo[] accionesPost = typeof(PrioridadesController)
            .GetMethods()
            .Where(método => método.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Length > 0)
            .ToArray();

        Assert.NotEmpty(accionesPost);
        Assert.All(accionesPost, método => Assert.NotEmpty(
            método.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true)));
    }

    private static PrioridadesController CrearController(IPrioridadService servicio)
    {
        var controller = new PrioridadesController(servicio);
        var context = new DefaultHttpContext();
        controller.TempData = new TempDataDictionary(context, Substitute.For<ITempDataProvider>());
        return controller;
    }
}
