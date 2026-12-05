using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.ViewModels.Usuarios;
using ComercioWeb.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[TienePermiso(Permisos.CrearUsuario)]
[Authorize(Roles = "Administrador")]
public sealed class UsuariosController(IUserAdministrationService userAdministrationService) : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateUsuarioViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateUsuarioViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await userAdministrationService.CreateAsync(
            new CreateUserParameters(model.Email, model.Role, model.TemporaryPassword),
            cancellationToken);
        if (!result.EsExito)
        {
            ModelState.AddModelError(string.Empty, result.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "La cuenta se creó correctamente. El usuario deberá cambiar la contraseña al iniciar sesión.";
        return RedirectToAction(nameof(Create));
    }
}
