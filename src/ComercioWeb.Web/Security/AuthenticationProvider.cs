using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ComercioWeb.Web.Security;

public sealed class AuthenticationProvider(SignInManager<Usuario> signInManager) : IAuthenticationProvider
{
    public async Task<AuthenticationResult> SignInAsync(
        Usuario usuario,
        string password,
        bool recordarme,
        CancellationToken cancellationToken = default)
    {
        SignInResult result = await signInManager.PasswordSignInAsync(
            usuario,
            password,
            recordarme,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return new AuthenticationResult(false, "CUENTA_BLOQUEADA", "La cuenta está bloqueada.", true);
        }

        if (!result.Succeeded)
        {
            return new AuthenticationResult(false, "CUENTA_CREDENCIALES_INVALIDAS", "El email o password no son correctos.");
        }

        return new AuthenticationResult(
            true,
            null,
            "El inicio de sesión fue correcto.",
            DebeCambiarContraseña: usuario.DebeCambiarContraseña);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        await signInManager.SignOutAsync();
    }
}
