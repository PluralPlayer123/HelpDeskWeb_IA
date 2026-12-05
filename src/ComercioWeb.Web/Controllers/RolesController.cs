using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[TienePermiso(Permisos.CrearUsuario)]
[Authorize(Roles = "Administrador")]
public sealed class RolesController(IUserAdministrationService userAdministrationService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        string? search = null,
        System.Ulid? usuarioUrlId = null,
        CancellationToken cancellationToken = default,
        string? error = null)
    {
        Result<PagedResult<AdministrationUserData>> resultado = await userAdministrationService.GetUsersPageAsync(
            new UsersAdministrationQuery(pageNumber, search),
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            return View(CreateErrorViewModel(pageNumber, search, resultado.Mensaje));
        }

        UserRolesData? usuario = null;
        if (usuarioUrlId.HasValue)
        {
            Result<UserRolesData> resultadoUsuario = await userAdministrationService.GetUserRolesAsync(
                usuarioUrlId.Value,
                cancellationToken);
            if (!resultadoUsuario.EsExito || resultadoUsuario.Valor is null)
            {
                return NotFound();
            }

            usuario = resultadoUsuario.Valor;
        }

        PagedResult<AdministrationUserData> page = resultado.Valor;
        return View(new RolUsuarioViewModel
        {
            Usuarios = page.Items,
            PageNumber = page.PageNumber,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
            Search = search,
            UsuarioSeleccionado = usuario,
            Error = error
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(
        RolUsuarioViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index), new
            {
                pageNumber = model.PageNumber,
                search = model.Search,
                usuarioUrlId = model.UsuarioUrlId,
                error = "La solicitud de asignación de rol no es válida."
            });
        }

        Result resultado = await userAdministrationService.SetUserRoleAsync(
            new UserRoleOperation(model.UsuarioUrlId, model.Rol, model.Asignar),
            cancellationToken);
        TempData[resultado.EsExito ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index), new
        {
            pageNumber = model.PageNumber,
            search = model.Search,
            usuarioUrlId = model.UsuarioUrlId
        });
    }

    private static RolUsuarioViewModel CreateErrorViewModel(int pageNumber, string? search, string error)
    {
        return new RolUsuarioViewModel
        {
            PageNumber = pageNumber,
            Search = search,
            Error = error
        };
    }
}
