using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

public sealed class CuentaController(
    IAuthenticationService authenticationService,
    IAccountService accountService,
    IUsuarioActual usuarioActual,
    IWebHostEnvironment environment) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await authenticationService.SignInAsync(
            new SignInParameters(model.Email, model.Password, model.Recordarme),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        if (resultado.Valor?.DebeCambiarContraseña == true)
        {
            return RedirectToAction("CambiarContraseña");
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public IActionResult CambiarContraseña()
    {
        return View(new CambiarContraseñaViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarContraseña(
        CambiarContraseñaViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (usuarioActual.UsuarioId is not int usuarioId)
        {
            return Challenge();
        }

        var resultado = await accountService.ChangePasswordAsync(
            new ChangePasswordParameters(usuarioId, model.PasswordActual, model.NuevoPassword),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "El password se cambió correctamente.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public IActionResult Logout()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await authenticationService.SignOutAsync(cancellationToken);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult RecuperarContraseña()
    {
        return View(new RecuperarContraseñaViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecuperarContraseña(
        RecuperarContraseñaViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await accountService.RequestPasswordResetAsync(model.Email, cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        if (environment.IsDevelopment() && resultado.Valor?.Token is string token)
        {
            model.Token = token;
            ViewData["Mensaje"] = "Token generado para desarrollo. Completa el nuevo password.";
            return View("RestablecerContraseña", model);
        }

        TempData["Mensaje"] = "Si el email existe, recibirás instrucciones para recuperar el password.";
        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult RestablecerContraseña(string? email, string? token)
    {
        if (!environment.IsDevelopment())
        {
            return RedirectToAction("RecuperarContraseña");
        }

        return View(new RecuperarContraseñaViewModel
        {
            Email = email ?? string.Empty,
            Token = token
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerContraseña(
        RecuperarContraseñaViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await accountService.ResetPasswordAsync(
            new ResetPasswordParameters(model.Email, model.Token, model.NuevoPassword),
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        TempData["Mensaje"] = "El password se restableció correctamente.";
        return RedirectToAction("Login");
    }
}
