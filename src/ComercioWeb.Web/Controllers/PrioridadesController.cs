using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Prioridades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[TienePermiso(Permisos.CrearUsuario)]
[Authorize(Roles = "Administrador")]
public sealed class PrioridadesController(IPrioridadService prioridadService) : Controller
{
    private const string DefaultPriorityName = "Media";

    [HttpGet]
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        bool? estaActiva = null,
        CancellationToken cancellationToken = default)
    {
        Result<PagedResult<PrioridadData>> resultado = await prioridadService.GetPageAsync(
            new PrioridadesQuery(pageNumber, estaActiva),
            cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? View(CreateErrorListViewModel(pageNumber, estaActiva, resultado.Mensaje))
            : View(ToListViewModel(resultado.Valor, estaActiva));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PrioridadViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrioridadViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Result<PrioridadData> resultado = await prioridadService.CreateAsync(ToParameters(model), cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "La prioridad se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<PrioridadData> resultado = await prioridadService.GetByUrlIdAsync(urlId, cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? NotFound()
            : View(ToViewModel(resultado.Valor));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        System.Ulid urlId,
        PrioridadViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Result<PrioridadData> resultado = await prioridadService.UpdateAsync(
            urlId,
            ToParameters(model),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            model.EstaProtegida = resultado.Error == CodigosError.PrioridadMediaProtegida;
            return View(model);
        }

        TempData["Mensaje"] = "La prioridad se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(
        System.Ulid urlId,
        bool activar,
        CancellationToken cancellationToken)
    {
        Result resultado = activar
            ? await prioridadService.ActivateAsync(urlId, cancellationToken)
            : await prioridadService.DeactivateAsync(urlId, cancellationToken);
        TempData[resultado.EsExito ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<PrioridadData> resultado = await prioridadService.GetByUrlIdAsync(urlId, cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? NotFound()
            : View(ToViewModel(resultado.Valor));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result resultado = await prioridadService.DeleteAsync(urlId, cancellationToken);
        TempData[resultado.EsExito ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private static PrioridadesListViewModel CreateErrorListViewModel(int pageNumber, bool? estaActiva, string error)
    {
        return new PrioridadesListViewModel
        {
            PageNumber = pageNumber,
            EstaActiva = estaActiva,
            Error = error
        };
    }

    private static PrioridadesListViewModel ToListViewModel(PagedResult<PrioridadData> página, bool? estaActiva)
    {
        return new PrioridadesListViewModel
        {
            Prioridades = página.Items.Select(ToViewModel).ToArray(),
            PageNumber = página.PageNumber,
            PageSize = página.PageSize,
            TotalCount = página.TotalCount,
            EstaActiva = estaActiva
        };
    }

    private static PrioridadViewModel ToViewModel(PrioridadData data)
    {
        return new PrioridadViewModel
        {
            UrlId = data.UrlId,
            Nombre = data.Nombre,
            Descripción = data.Descripción,
            EstaActiva = data.EstaActiva,
            Orden = data.Orden,
            EstaProtegida = string.Equals(data.Nombre, DefaultPriorityName, StringComparison.OrdinalIgnoreCase)
        };
    }

    private static PrioridadParameters ToParameters(PrioridadViewModel model)
    {
        return new PrioridadParameters(model.Nombre, model.Descripción, model.Orden);
    }
}
