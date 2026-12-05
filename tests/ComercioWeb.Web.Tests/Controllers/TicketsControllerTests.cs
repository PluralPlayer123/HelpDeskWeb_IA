using System.Reflection;
using System.Security.Claims;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class TicketsControllerTests
{
    [Fact]
    public async Task Index_CuandoUsuarioEsAdministrador_ConsultaTodosYMapeaTickets()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ICategoríaService categoríaService = Substitute.For<ICategoríaService>();
        IPrioridadService prioridadService = Substitute.For<IPrioridadService>();
        ITicketOptionsService optionsService = Substitute.For<ITicketOptionsService>();
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        usuarioActual.UsuarioId.Returns(7);
        System.Ulid urlId = System.Ulid.NewUlid();
        var página = new PagedResult<TicketListItemData>(
            [new TicketListItemData(urlId, "Acceso", "solicitante", DateTime.UtcNow, "Alta", 7)], 1, 10, 1);
        ticketService.GetPageAsync(Arg.Any<TicketsQuery>(), 7, true, Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<TicketListItemData>>.Exito(página));
        var controller = CrearController(ticketService, categoríaService, prioridadService, optionsService, usuarioActual, esAdministrador: true);

        IActionResult resultado = await controller.Index(cancellationToken: CancellationToken.None);

        var vista = Assert.IsType<ViewResult>(resultado);
        TicketListItemViewModel modelo = Assert.IsType<TicketListItemViewModel[]>(vista.Model).Single();
        Assert.Equal(urlId, modelo.UrlId);
        Assert.Equal("Acceso", modelo.Titulo);
        await ticketService.Received(1).GetPageAsync(new TicketsQuery(1, null), 7, true, CancellationToken.None);
    }

    [Fact]
    public async Task Create_CuandoSeConsultaDespues_MuestraTicketSoloAlPropietarioYAdministrador()
    {
        ITicketService ticketService = CrearTicketServiceConAlmacenTemporal();
        var model = new CrearTicketViewModel { Titulo = "Acceso" };
        var creador = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7));

        IActionResult createResult = await creador.Create(model, CancellationToken.None);
        IActionResult ownerResult = await CrearController(ticketService, ServiciosCategoríaVacios(),
            ServiciosPrioridadVacios(), ServiciosOpcionesVacias(), CrearUsuarioActual(7))
            .Index(cancellationToken: CancellationToken.None);
        IActionResult otherUserResult = await CrearController(ticketService, ServiciosCategoríaVacios(),
            ServiciosPrioridadVacios(), ServiciosOpcionesVacias(), CrearUsuarioActual(8))
            .Index(cancellationToken: CancellationToken.None);
        IActionResult adminResult = await CrearController(ticketService, ServiciosCategoríaVacios(),
            ServiciosPrioridadVacios(), ServiciosOpcionesVacias(), CrearUsuarioActual(9), true)
            .Index(cancellationToken: CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(createResult);
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyCollection<TicketListItemViewModel>>(
            Assert.IsType<ViewResult>(ownerResult).Model));
        Assert.Empty(Assert.IsAssignableFrom<IReadOnlyCollection<TicketListItemViewModel>>(
            Assert.IsType<ViewResult>(otherUserResult).Model));
        Assert.Single(Assert.IsAssignableFrom<IReadOnlyCollection<TicketListItemViewModel>>(
            Assert.IsType<ViewResult>(adminResult).Model));
    }

    [Fact]
    public async Task Index_CuandoUsuarioNoEsAdministrador_ConsultaSoloSuAlcance()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.GetPageAsync(Arg.Any<TicketsQuery>(), 8, false, Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<TicketListItemData>>.Exito(new PagedResult<TicketListItemData>([], 1, 10, 0)));
        var controller = CrearController(ticketService, Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(), Substitute.For<ITicketOptionsService>(), CrearUsuarioActual(8));

        await controller.Index(cancellationToken: CancellationToken.None);

        await ticketService.Received(1).GetPageAsync(new TicketsQuery(1, null), 8, false, CancellationToken.None);
    }

    [Fact]
    public async Task Index_CuandoUsuarioActualNoExiste_DevuelveForbidSinConsultarServicio()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        var controller = CrearController(
            ticketService,
            Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(),
            Substitute.For<ITicketOptionsService>(),
            Substitute.For<IUsuarioActual>());

        IActionResult resultado = await controller.Index(cancellationToken: CancellationToken.None);

        Assert.IsType<ForbidResult>(resultado);
        await ticketService.DidNotReceive().GetPageAsync(
            Arg.Any<TicketsQuery>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoEsValido_UsaUsuarioActualYRedireccionaADetalle()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        System.Ulid prioridadUrlId = System.Ulid.NewUlid();
        System.Ulid categoríaUrlId = System.Ulid.NewUlid();
        System.Ulid agenteUrlId = System.Ulid.NewUlid();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        var model = new CrearTicketViewModel
        {
            Titulo = "Acceso",
            Descripcion = " No puedo iniciar sesión ",
            PrioridadUrlId = prioridadUrlId,
            CategoriaUrlId = categoríaUrlId,
            AgenteAsignadoUrlId = agenteUrlId
        };
        ticketService.CreateTicketAsync(Arg.Any<TicketCreationParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<TicketCreationResult>.Exito(new TicketCreationResult(ticketUrlId, 42)));
        var controller = CrearController(
            ticketService,
            Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(),
            Substitute.For<ITicketOptionsService>(),
            CrearUsuarioActual(7));

        IActionResult resultado = await controller.Create(model, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redirect.ActionName);
        Assert.Equal(ticketUrlId, redirect.RouteValues!["urlId"]);
        await ticketService.Received(1).CreateTicketAsync(
            new TicketCreationParameters("Acceso", " No puedo iniciar sesión ", prioridadUrlId, categoríaUrlId, 7, agenteUrlId),
            CancellationToken.None);
    }

    [Fact]
    public async Task Create_CuandoModelStateNoEsValido_RecargaOpcionesYNoCreaTicket()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ICategoríaService categoríaService = CrearCategoríasService();
        IPrioridadService prioridadService = CrearPrioridadesService();
        ITicketOptionsService optionsService = CrearOptionsService();
        var controller = CrearController(ticketService, categoríaService, prioridadService, optionsService, CrearUsuarioActual(7));
        controller.ModelState.AddModelError(nameof(CrearTicketViewModel.Titulo), "Título obligatorio.");
        var model = new CrearTicketViewModel { Titulo = "Enviado" };

        IActionResult resultado = await controller.Create(model, CancellationToken.None);

        Assert.Same(model, Assert.IsType<ViewResult>(resultado).Model);
        Assert.Single(model.Categorias);
        Assert.Single(model.Prioridades);
        Assert.Single(model.Destinatarios);
        await ticketService.DidNotReceive().CreateTicketAsync(Arg.Any<TicketCreationParameters>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoServicioFalla_MuestraErrorYConservaModelo()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.CreateTicketAsync(Arg.Any<TicketCreationParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<TicketCreationResult>.Fallo("ERROR", "No fue posible crear el ticket."));
        var controller = CrearController(ticketService, CrearCategoríasService(), CrearPrioridadesService(),
            CrearOptionsService(), CrearUsuarioActual(7));
        var model = new CrearTicketViewModel { Titulo = "Acceso" };

        IActionResult resultado = await controller.Create(model, CancellationToken.None);

        Assert.Same(model, Assert.IsType<ViewResult>(resultado).Model);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, error => error.ErrorMessage == "No fue posible crear el ticket.");
        Assert.Single(model.Categorias);
        Assert.Single(model.Prioridades);
        Assert.Single(model.Destinatarios);
    }

    [Fact]
    public async Task Details_CuandoServicioFallaPorAccesoDenegado_DevuelveForbid()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        ticketService.GetDetailsAsync(urlId, 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetailsData>.Fallo(CodigosError.TicketAccesoNoAutorizado, "Acceso denegado."));
        var controller = CrearController(
            ticketService,
            Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(),
            Substitute.For<ITicketOptionsService>(),
            CrearUsuarioActual(7));

        IActionResult resultado = await controller.Details(urlId, cancellationToken: CancellationToken.None);

        Assert.IsType<ForbidResult>(resultado);
    }

    [Fact]
    public async Task Details_CuandoEsExitoso_CargaLaPaginaSolicitadaDeComentarios()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        IComentarioService comentarioService = Substitute.For<IComentarioService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid comentarioUrlId = System.Ulid.NewUlid();
        ticketService.GetDetailsAsync(ticketUrlId, 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetailsData>.Exito(CrearTicketDetails(ticketUrlId)));
        var página = new PagedResult<ComentarioData>(
            [new ComentarioData(comentarioUrlId, "No puedo acceder", "usuario")], 2, 10, 12);
        comentarioService.GetPageAsync(ticketUrlId, new ComentarioQuery(2), 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<ComentarioData>>.Exito(página));
        var controller = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7), comentarioService: comentarioService);

        IActionResult resultado = await controller.Details(ticketUrlId, 2, CancellationToken.None);

        TicketDetailsViewModel modelo = Assert.IsType<TicketDetailsViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        ComentarioViewModel comentario = Assert.Single(modelo.Comentarios);
        Assert.Equal(comentarioUrlId, comentario.UrlId);
        Assert.Equal("usuario", comentario.NombreUsuario);
        Assert.Equal(2, modelo.NumeroPaginaComentarios);
        Assert.Equal(12, modelo.TotalComentarios);
        Assert.Equal(2, modelo.TotalPaginasComentarios);
    }

    [Fact]
    public async Task CreateComment_CuandoEsValido_UsaUsuarioActualYRedireccionaADetalle()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        IComentarioService comentarioService = Substitute.For<IComentarioService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        comentarioService.CreateAsync(Arg.Any<ComentarioCreationParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result.Exito());
        var controller = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7), comentarioService: comentarioService);

        IActionResult resultado = await controller.CreateComment(
            ticketUrlId, new CrearComentarioViewModel { Contenido = "Comentario" }, cancellationToken: CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redirect.ActionName);
        Assert.Equal(ticketUrlId, redirect.RouteValues!["urlId"]);
        await comentarioService.Received(1).CreateAsync(
            new ComentarioCreationParameters(ticketUrlId, "Comentario", 7, false), CancellationToken.None);
    }

    [Fact]
    public async Task CreateComment_CuandoModelStateNoEsValido_ConservaContenidoYNoCreaComentario()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        IComentarioService comentarioService = Substitute.For<IComentarioService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ticketService.GetDetailsAsync(ticketUrlId, 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetailsData>.Exito(CrearTicketDetails(ticketUrlId)));
        comentarioService.GetPageAsync(ticketUrlId, Arg.Any<ComentarioQuery>(), 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<ComentarioData>>.Exito(new PagedResult<ComentarioData>([], 1, 10, 0)));
        var controller = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7), comentarioService: comentarioService);
        controller.ModelState.AddModelError(nameof(CrearComentarioViewModel.Contenido), "El comentario es obligatorio.");
        var model = new CrearComentarioViewModel { Contenido = "Texto enviado" };

        IActionResult resultado = await controller.CreateComment(ticketUrlId, model, cancellationToken: CancellationToken.None);

        var vista = Assert.IsType<ViewResult>(resultado);
        Assert.Equal("Details", vista.ViewName);
        TicketDetailsViewModel detalle = Assert.IsType<TicketDetailsViewModel>(vista.Model);
        Assert.Same(model, detalle.NuevoComentario);
        Assert.Contains(controller.ModelState[nameof(CrearComentarioViewModel.Contenido)]!.Errors,
            error => error.ErrorMessage == "El comentario es obligatorio.");
        await comentarioService.DidNotReceive().CreateAsync(
            Arg.Any<ComentarioCreationParameters>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateComment_CuandoReglaDeNegocioFalla_ConservaContenidoYAgregaError()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        IComentarioService comentarioService = Substitute.For<IComentarioService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ticketService.GetDetailsAsync(ticketUrlId, 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetailsData>.Exito(CrearTicketDetails(ticketUrlId)));
        comentarioService.GetPageAsync(ticketUrlId, Arg.Any<ComentarioQuery>(), 7, false, Arg.Any<CancellationToken>())
            .Returns(Result<PagedResult<ComentarioData>>.Exito(new PagedResult<ComentarioData>([], 1, 10, 0)));
        comentarioService.CreateAsync(Arg.Any<ComentarioCreationParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fallo(CodigosError.TicketEstadoNoPermitido, "No se pueden agregar comentarios."));
        var controller = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7), comentarioService: comentarioService);
        var model = new CrearComentarioViewModel { Contenido = "Texto enviado" };

        IActionResult resultado = await controller.CreateComment(ticketUrlId, model, cancellationToken: CancellationToken.None);

        TicketDetailsViewModel detalle = Assert.IsType<TicketDetailsViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Same(model, detalle.NuevoComentario);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "No se pueden agregar comentarios.");
    }

    [Fact]
    public async Task DeleteComment_CuandoEsExitoso_UsaLosDosUrlIdsYRedirecciona()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        IComentarioService comentarioService = Substitute.For<IComentarioService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid comentarioUrlId = System.Ulid.NewUlid();
        comentarioService.DeleteAsync(ticketUrlId, comentarioUrlId, true, Arg.Any<CancellationToken>())
            .Returns(Result.Exito());
        var controller = CrearController(ticketService, ServiciosCategoríaVacios(), ServiciosPrioridadVacios(),
            ServiciosOpcionesVacias(), CrearUsuarioActual(7), esAdministrador: true, comentarioService: comentarioService);

        IActionResult resultado = await controller.DeleteComment(ticketUrlId, comentarioUrlId, 3, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redirect.ActionName);
        Assert.Equal(ticketUrlId, redirect.RouteValues!["urlId"]);
        Assert.Equal(3, redirect.RouteValues["pageNumber"]);
        await comentarioService.Received(1).DeleteAsync(ticketUrlId, comentarioUrlId, true, CancellationToken.None);
    }

    [Fact]
    public async Task Edit_CuandoServicioExitoso_MapeaDatosYOpciones()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid categoriaUrlId = System.Ulid.NewUlid();
        System.Ulid prioridadUrlId = System.Ulid.NewUlid();
        System.Ulid agenteUrlId = System.Ulid.NewUlid();
        ticketService.GetDetailsAsync(ticketUrlId, 7, true, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetailsData>.Exito(new TicketDetailsData(
                ticketUrlId, "Acceso", "Detalle", "Abierto", "solicitante", DateTime.UtcNow,
                "Soporte", categoriaUrlId, "Alta", prioridadUrlId, "agente", agenteUrlId)));
        var controller = CrearController(
            ticketService,
            CrearCategoríasService(),
            CrearPrioridadesService(),
            CrearOptionsService(),
            CrearUsuarioActual(7));

        IActionResult resultado = await controller.Edit(ticketUrlId, CancellationToken.None);

        EditarTicketViewModel modelo = Assert.IsType<EditarTicketViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal(categoriaUrlId, modelo.CategoriaUrlId);
        Assert.Equal(prioridadUrlId, modelo.PrioridadUrlId);
        Assert.Equal(agenteUrlId, modelo.AgenteAsignadoUrlId);
        Assert.Single(modelo.Categorias);
        Assert.Single(modelo.Prioridades);
        Assert.Single(modelo.Destinatarios);
    }

    [Fact]
    public async Task EditPost_CuandoEsExitoso_ActualizaConUrlIdsYRedirecciona()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid prioridadUrlId = System.Ulid.NewUlid();
        System.Ulid categoriaUrlId = System.Ulid.NewUlid();
        System.Ulid agenteUrlId = System.Ulid.NewUlid();
        ticketService.UpdateAsync(ticketUrlId, Arg.Any<TicketUpdateParameters>(), true, Arg.Any<CancellationToken>())
            .Returns(Result.Exito());
        var controller = CrearController(
            ticketService,
            Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(),
            Substitute.For<ITicketOptionsService>(),
            CrearUsuarioActual(7));
        var model = new EditarTicketViewModel
        {
            Titulo = "Acceso",
            Descripcion = "Detalle",
            PrioridadUrlId = prioridadUrlId,
            CategoriaUrlId = categoriaUrlId,
            AgenteAsignadoUrlId = agenteUrlId
        };

        IActionResult resultado = await controller.Edit(ticketUrlId, model, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redirect.ActionName);
        await ticketService.Received(1).UpdateAsync(
            ticketUrlId,
            new TicketUpdateParameters("Acceso", "Detalle", prioridadUrlId, categoriaUrlId, agenteUrlId),
            true,
            CancellationToken.None);
    }

    [Fact]
    public async Task DeleteConfirmed_CuandoServicioExitoso_EliminaYRedireccionaAlListado()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ticketService.DeleteAsync(ticketUrlId, true, Arg.Any<CancellationToken>()).Returns(Result.Exito());
        var controller = CrearController(
            ticketService,
            Substitute.For<ICategoríaService>(),
            Substitute.For<IPrioridadService>(),
            Substitute.For<ITicketOptionsService>(),
            CrearUsuarioActual(7));

        IActionResult resultado = await controller.DeleteConfirmed(ticketUrlId, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Index), redirect.ActionName);
        await ticketService.Received(1).DeleteAsync(ticketUrlId, true, CancellationToken.None);
    }

    [Fact]
    public void AccionesPost_TienenValidacionAntiforgery()
    {
        MethodInfo[] accionesPost = typeof(TicketsController).GetMethods()
            .Where(método => método.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Length > 0)
            .ToArray();

        Assert.NotEmpty(accionesPost);
        Assert.All(accionesPost, método => Assert.NotEmpty(
            método.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true)));
    }

    private static TicketsController CrearController(
        ITicketService ticketService,
        ICategoríaService categoríaService,
        IPrioridadService prioridadService,
        ITicketOptionsService optionsService,
        IUsuarioActual usuarioActual,
        bool esAdministrador = false,
        IComentarioService? comentarioService = null)
    {
        var controller = new TicketsController(
            ticketService, categoríaService, prioridadService, optionsService,
            comentarioService ?? Substitute.For<IComentarioService>(), usuarioActual)
        {
            TempData = Substitute.For<ITempDataDictionary>(),
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        esAdministrador ? [new Claim(ClaimTypes.Role, TicketAuthorization.AdministratorRole)] : [],
                        "Test"))
                }
            }
        };
        return controller;
    }

    private static TicketDetailsData CrearTicketDetails(System.Ulid urlId)
    {
        return new TicketDetailsData(
            urlId, "Acceso", "Detalle", "Abierto", "solicitante", DateTime.UtcNow,
            null, null, null, null, null, null);
    }

    private static IUsuarioActual CrearUsuarioActual(int usuarioId)
    {
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        usuarioActual.UsuarioId.Returns(usuarioId);
        return usuarioActual;
    }

    private static ITicketService CrearTicketServiceConAlmacenTemporal()
    {
        ITicketService servicio = Substitute.For<ITicketService>();
        var tickets = new List<TicketListItemData>();
        servicio.CreateTicketAsync(Arg.Any<TicketCreationParameters>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => CrearTicket(callInfo.Arg<TicketCreationParameters>(), tickets));
        servicio.GetPageAsync(Arg.Any<TicketsQuery>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => ConsultarTickets(callInfo.ArgAt<int>(1), callInfo.ArgAt<bool>(2), tickets));
        return servicio;
    }

    private static Task<Result<TicketCreationResult>> CrearTicket(
        TicketCreationParameters parámetros,
        ICollection<TicketListItemData> tickets)
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        tickets.Add(new TicketListItemData(urlId, parámetros.Titulo!, "solicitante", DateTime.UtcNow, null, parámetros.SolicitanteId));
        return Task.FromResult(Result<TicketCreationResult>.Exito(new TicketCreationResult(urlId, 1)));
    }

    private static Task<Result<PagedResult<TicketListItemData>>> ConsultarTickets(
        int usuarioId,
        bool esAdministrador,
        IReadOnlyCollection<TicketListItemData> tickets)
    {
        TicketListItemData[] items = tickets.Where(ticket => esAdministrador || ticket.SolicitanteId == usuarioId).ToArray();
        return Task.FromResult(Result<PagedResult<TicketListItemData>>.Exito(
            new PagedResult<TicketListItemData>(items, 1, 10, items.Length)));
    }

    private static ICategoríaService ServiciosCategoríaVacios() => Substitute.For<ICategoríaService>();

    private static IPrioridadService ServiciosPrioridadVacios() => Substitute.For<IPrioridadService>();

    private static ITicketOptionsService ServiciosOpcionesVacias() => Substitute.For<ITicketOptionsService>();

    private static ICategoríaService CrearCategoríasService()
    {
        ICategoríaService servicio = Substitute.For<ICategoríaService>();
        servicio.GetActiveAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyCollection<CategoríaData>>.Exito(
                [new CategoríaData(System.Ulid.NewUlid(), "Soporte", null, true, 1)]));
        return servicio;
    }

    private static IPrioridadService CrearPrioridadesService()
    {
        IPrioridadService servicio = Substitute.For<IPrioridadService>();
        servicio.GetActiveAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyCollection<PrioridadData>>.Exito(
                [new PrioridadData(System.Ulid.NewUlid(), "Alta", null, true, 1)]));
        return servicio;
    }

    private static ITicketOptionsService CrearOptionsService()
    {
        ITicketOptionsService servicio = Substitute.For<ITicketOptionsService>();
        servicio.GetRecipientsAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyCollection<TicketRecipientData>>.Exito(
                [new TicketRecipientData(9, System.Ulid.NewUlid(), "Agente")]));
        return servicio;
    }
}
