using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Categorías;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[TienePermiso(Permisos.CrearUsuario)]
[Authorize(Roles = "Administrador")]
public sealed class CategoríasController(ICategoríaService categoríaService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        string? search = null,
        bool? estaActiva = null,
        CancellationToken cancellationToken = default)
    {
        Result<PagedResult<CategoríaData>> resultado = await categoríaService.GetPageAsync(
            new CategoríasQuery(pageNumber, search, estaActiva),
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            return View(new CategoríasListViewModel
            {
                PageNumber = pageNumber,
                Search = search,
                EstaActiva = estaActiva,
                Error = resultado.Mensaje
            });
        }

        PagedResult<CategoríaData> página = resultado.Valor;
        return View(new CategoríasListViewModel
        {
            Categorías = página.Items,
            PageNumber = página.PageNumber,
            PageSize = página.PageSize,
            TotalCount = página.TotalCount,
            Search = search,
            EstaActiva = estaActiva
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoríaViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoríaViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Result<CategoríaData> resultado = await categoríaService.CreateAsync(
            new CategoríaParameters(model.Nombre, model.Descripción, model.Orden),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "La categoría se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<CategoríaData> resultado = await categoríaService.GetByUrlIdAsync(urlId, cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? NotFound()
            : View(ToViewModel(resultado.Valor));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        System.Ulid urlId,
        CategoríaViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Result<CategoríaData> resultado = await categoríaService.UpdateAsync(
            urlId,
            new CategoríaParameters(model.Nombre, model.Descripción, model.Orden),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "La categoría se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmarEstado(
        System.Ulid urlId,
        bool activar,
        CancellationToken cancellationToken)
    {
        Result<CategoríaData> resultado = await categoríaService.GetByUrlIdAsync(urlId, cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            return NotFound();
        }

        return View("ConfirmarEstado", new CategoríaViewModel
        {
            UrlId = urlId,
            Nombre = resultado.Valor.Nombre,
            EstaActiva = activar
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(
        System.Ulid urlId,
        bool activar,
        CancellationToken cancellationToken)
    {
        Result resultado = activar
            ? await categoríaService.ActivateAsync(urlId, cancellationToken)
            : await categoríaService.DeactivateAsync(urlId, cancellationToken);
        if (!resultado.EsExito)
        {
            return NotFound();
        }

        TempData["Mensaje"] = activar ? "La categoría se activó correctamente." : "La categoría se desactivó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result<CategoríaData> resultado = await categoríaService.GetByUrlIdAsync(urlId, cancellationToken);
        return !resultado.EsExito || resultado.Valor is null
            ? NotFound()
            : View(ToViewModel(resultado.Valor));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Ulid urlId, CancellationToken cancellationToken)
    {
        Result resultado = await categoríaService.DeleteAsync(urlId, cancellationToken);
        if (!resultado.EsExito)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "La categoría se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private static CategoríaViewModel ToViewModel(CategoríaData data)
    {
        return new CategoríaViewModel
        {
            UrlId = data.UrlId,
            Nombre = data.Nombre,
            Descripción = data.Descripción,
            EstaActiva = data.EstaActiva,
            Orden = data.Orden
        };
    }
}
