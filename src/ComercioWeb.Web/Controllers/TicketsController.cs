using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Entidades.Security;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComercioWeb.Web.Controllers;

public sealed class TicketsController(
    ITicketService ticketService,
    ICategoríaService categoríaService,
    IPrioridadService prioridadService,
    ITicketOptionsService ticketOptionsService,
    IComentarioService comentarioService,
    IUsuarioActual usuarioActual) : Controller
{
    [HttpGet]
    [TienePermiso(Permisos.Tickets.Ver)]
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        int? usuarioId = usuarioActual.UsuarioId;
        if (usuarioId is null)
        {
            return Forbid();
        }

        Result<PagedResult<TicketListItemData>> resultado = await ticketService.GetPageAsync(
            new TicketsQuery(pageNumber, search),
            usuarioId.Value,
            User.IsInRole(TicketAuthorization.AdministratorRole),
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            ViewBag.Error = resultado.Mensaje;
            return View(Array.Empty<TicketListItemViewModel>());
        }

        ViewBag.PageNumber = resultado.Valor.PageNumber;
        ViewBag.PageSize = resultado.Valor.PageSize;
        ViewBag.TotalCount = resultado.Valor.TotalCount;
        ViewBag.Search = search;
        return View(resultado.Valor.Items.Select(ToListItemViewModel).ToArray());
    }

    [HttpGet]
    [TienePermiso(Permisos.Tickets.Crear)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        CrearTicketViewModel model = await CreateTicketViewModelAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [TienePermiso(Permisos.Tickets.Crear)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CrearTicketViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCreateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        int? usuarioId = usuarioActual.UsuarioId;
        if (usuarioId is null)
        {
            return Forbid();
        }

        Result<TicketCreationResult> resultado = await ticketService.CreateTicketAsync(
            new TicketCreationParameters(
                model.Titulo,
                model.Descripcion,
                model.PrioridadUrlId,
                model.CategoriaUrlId,
                usuarioId.Value,
                model.AgenteAsignadoUrlId),
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await PopulateCreateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Mensaje"] = "El ticket se creó correctamente.";
        return RedirectToAction(nameof(Details), new { urlId = resultado.Valor.UrlId });
    }

    [HttpGet]
    [TienePermiso(Permisos.Tickets.Detalle)]
    public async Task<IActionResult> Details(
        System.Ulid urlId,
        int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        int? usuarioId = usuarioActual.UsuarioId;
        if (usuarioId is null)
        {
            return Forbid();
        }

        Result<TicketDetailsViewModel> resultado = await GetDetailsViewModelAsync(
            urlId, pageNumber, usuarioId.Value, cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? MapTicketFailure(resultado.Error)
            : View(resultado.Valor);
    }

    [HttpPost]
    [TienePermiso(Permisos.Tickets.Crear)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateComment(
        System.Ulid urlId,
        [Bind(Prefix = nameof(TicketDetailsViewModel.NuevoComentario))] CrearComentarioViewModel model,
        int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        int? usuarioId = usuarioActual.UsuarioId;
        if (usuarioId is null)
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            Result resultado = await comentarioService.CreateAsync(
                new ComentarioCreationParameters(
                    urlId,
                    model.Contenido,
                    usuarioId.Value,
                    User.IsInRole(TicketAuthorization.AdministratorRole)),
                cancellationToken);
            if (resultado.EsExito)
            {
                TempData["Mensaje"] = "El comentario se agregó correctamente.";
                return RedirectToAction(nameof(Details), new { urlId, pageNumber = 1 });
            }

            if (resultado.Error is CodigosError.TicketNoEncontrado or CodigosError.TicketAccesoNoAutorizado)
            {
                return MapTicketFailure(resultado.Error);
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }

        Result<TicketDetailsViewModel> detalle = await GetDetailsViewModelAsync(
            urlId, pageNumber, usuarioId.Value, cancellationToken);
        if (!detalle.EsExito || detalle.Valor is null)
        {
            return MapTicketFailure(detalle.Error);
        }

        detalle.Valor.NuevoComentario = model;
        return View("Details", detalle.Valor);
    }

    [HttpPost]
    [TienePermiso(Permisos.Tickets.Eliminar)]
    [Authorize(Roles = TicketAuthorization.AdministratorRole)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(
        System.Ulid urlId,
        System.Ulid comentarioUrlId,
        int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        Result resultado = await comentarioService.DeleteAsync(
            urlId,
            comentarioUrlId,
            User.IsInRole(TicketAuthorization.AdministratorRole),
            cancellationToken);
        if (!resultado.EsExito)
        {
            return MapTicketFailure(resultado.Error);
        }

        TempData["Mensaje"] = "El comentario se eliminó correctamente.";
        return RedirectToAction(nameof(Details), new { urlId, pageNumber });
    }

    [HttpGet]
    [TienePermiso(Permisos.Tickets.Editar)]
    [Authorize(Roles = TicketAuthorization.AdministratorRole)]
    public async Task<IActionResult> Edit(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<TicketDetailsData> resultado = await ticketService.GetDetailsAsync(
            urlId,
            usuarioActual.UsuarioId ?? 0,
            esAdministrador: true,
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            return MapTicketFailure(resultado.Error);
        }

        EditarTicketViewModel model = await EditTicketViewModelAsync(resultado.Valor, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [TienePermiso(Permisos.Tickets.Editar)]
    [Authorize(Roles = TicketAuthorization.AdministratorRole)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        System.Ulid urlId,
        EditarTicketViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateEditOptionsAsync(model, cancellationToken);
            return View(model);
        }

        Result resultado = await ticketService.UpdateAsync(
            urlId,
            new TicketUpdateParameters(
                model.Titulo,
                model.Descripcion,
                model.PrioridadUrlId,
                model.CategoriaUrlId,
                model.AgenteAsignadoUrlId),
            esAdministrador: true,
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await PopulateEditOptionsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Mensaje"] = "El ticket se actualizó correctamente.";
        return RedirectToAction(nameof(Details), new { urlId });
    }

    [HttpGet]
    [TienePermiso(Permisos.Tickets.Eliminar)]
    [Authorize(Roles = TicketAuthorization.AdministratorRole)]
    public async Task<IActionResult> Delete(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<TicketDetailsData> resultado = await ticketService.GetDetailsAsync(
            urlId,
            usuarioActual.UsuarioId ?? 0,
            esAdministrador: true,
            cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? MapTicketFailure(resultado.Error)
            : View(ToDetailsViewModel(resultado.Valor));
    }

    [HttpPost]
    [TienePermiso(Permisos.Tickets.Eliminar)]
    [Authorize(Roles = TicketAuthorization.AdministratorRole)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result resultado = await ticketService.DeleteAsync(urlId, esAdministrador: true, cancellationToken);
        if (!resultado.EsExito)
        {
            return MapTicketFailure(resultado.Error);
        }

        TempData["Mensaje"] = "El ticket se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<CrearTicketViewModel> CreateTicketViewModelAsync(CancellationToken cancellationToken)
    {
        var model = new CrearTicketViewModel();
        await PopulateCreateOptionsAsync(model, cancellationToken);
        return model;
    }

    private async Task<EditarTicketViewModel> EditTicketViewModelAsync(
        TicketDetailsData details,
        CancellationToken cancellationToken)
    {
        var model = new EditarTicketViewModel
        {
            UrlId = details.UrlId,
            Titulo = details.Titulo,
            Descripcion = details.Descripcion,
            CategoriaUrlId = details.CategoriaUrlId,
            PrioridadUrlId = details.PrioridadUrlId,
            AgenteAsignadoUrlId = details.AgenteAsignadoUrlId
        };
        await PopulateEditOptionsAsync(model, cancellationToken);
        return model;
    }

    private async Task PopulateCreateOptionsAsync(CrearTicketViewModel model, CancellationToken cancellationToken)
    {
        (model.Categorias, model.Prioridades, model.Destinatarios) = await GetSelectionOptionsAsync(cancellationToken);
    }

    private async Task PopulateEditOptionsAsync(EditarTicketViewModel model, CancellationToken cancellationToken)
    {
        (model.Categorias, model.Prioridades, model.Destinatarios) = await GetSelectionOptionsAsync(cancellationToken);
    }

    private async Task<(IReadOnlyCollection<SelectListItem>, IReadOnlyCollection<SelectListItem>, IReadOnlyCollection<SelectListItem>)>
        GetSelectionOptionsAsync(CancellationToken cancellationToken)
    {
        Result<IReadOnlyCollection<CategoríaData>> categorías = await categoríaService.GetActiveAsync(cancellationToken);
        Result<IReadOnlyCollection<PrioridadData>> prioridades = await prioridadService.GetActiveAsync(cancellationToken);
        Result<IReadOnlyCollection<TicketRecipientData>> destinatarios =
            await ticketOptionsService.GetRecipientsAsync(cancellationToken);
        return (
            categorías.Valor?.Select(item => new SelectListItem(item.Nombre, item.UrlId.ToString())).ToArray() ?? [],
            prioridades.Valor?.Select(item => new SelectListItem(item.Nombre, item.UrlId.ToString())).ToArray() ?? [],
            destinatarios.Valor?.Select(item => new SelectListItem(item.Nombre, item.UrlId.ToString())).ToArray() ?? []);
    }

    private static IActionResult MapTicketFailure(string? error)
    {
        return error == CodigosError.TicketAccesoNoAutorizado ? new ForbidResult() : new NotFoundResult();
    }

    private static TicketListItemViewModel ToListItemViewModel(TicketListItemData data)
    {
        return new TicketListItemViewModel
        {
            UrlId = data.UrlId,
            Titulo = data.Titulo,
            NombreSolicitante = data.NombreSolicitante,
            FechaCreacion = data.FechaCreacion,
            NombrePrioridad = data.NombrePrioridad
        };
    }

    private static TicketDetailsViewModel ToDetailsViewModel(TicketDetailsData data)
    {
        return new TicketDetailsViewModel
        {
            UrlId = data.UrlId,
            Titulo = data.Titulo,
            Descripcion = data.Descripcion,
            Estado = data.Estado,
            NombreSolicitante = data.NombreSolicitante,
            FechaCreacion = data.FechaCreacion,
            NombreCategoria = data.NombreCategoria,
            NombrePrioridad = data.NombrePrioridad,
            NombreAgenteAsignado = data.NombreAgenteAsignado
        };
    }

    private async Task<Result<TicketDetailsViewModel>> GetDetailsViewModelAsync(
        System.Ulid urlId,
        int pageNumber,
        int usuarioId,
        CancellationToken cancellationToken)
    {
        bool esAdministrador = User.IsInRole(TicketAuthorization.AdministratorRole);
        Result<TicketDetailsData> ticket = await ticketService.GetDetailsAsync(
            urlId, usuarioId, esAdministrador, cancellationToken);
        if (!ticket.EsExito || ticket.Valor is null)
        {
            return Result<TicketDetailsViewModel>.Fallo(ticket.Error!, ticket.Mensaje);
        }

        Result<PagedResult<ComentarioData>> comentarios = await comentarioService.GetPageAsync(
            urlId, new ComentarioQuery(pageNumber), usuarioId, esAdministrador, cancellationToken);
        if (!comentarios.EsExito || comentarios.Valor is null)
        {
            return Result<TicketDetailsViewModel>.Fallo(comentarios.Error!, comentarios.Mensaje);
        }

        PagedResult<ComentarioData> página = comentarios.Valor;
        TicketDetailsViewModel model = ToDetailsViewModel(ticket.Valor);
        model.Comentarios = página.Items.Select(ToComentarioViewModel).ToArray();
        model.NumeroPaginaComentarios = página.PageNumber;
        model.TamanoPaginaComentarios = página.PageSize;
        model.TotalComentarios = página.TotalCount;
        model.TotalPaginasComentarios = página.TotalPages;
        return Result<TicketDetailsViewModel>.Exito(model);
    }

    private static ComentarioViewModel ToComentarioViewModel(ComentarioData data)
    {
        return new ComentarioViewModel
        {
            UrlId = data.UrlId,
            Contenido = data.Contenido,
            NombreUsuario = data.NombreUsuario
        };
    }
}
