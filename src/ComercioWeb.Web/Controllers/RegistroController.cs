using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[AllowAnonymous]
public sealed class RegistroController(IAccountService accountService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new RegistroViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        RegistroViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await accountService.RegisterAsync(
            new RegisterAccountParameters(model.Email, model.Password),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "La cuenta se creó correctamente. Ahora puedes iniciar sesión.";
        return RedirectToAction("Login", "Cuenta");
    }
}
