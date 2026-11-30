using ComercioWeb.Entidades;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IAuthenticationProvider
{
    Task<AuthenticationResult> SignInAsync(
        Usuario usuario,
        string password,
        bool recordarme,
        CancellationToken cancellationToken = default);

    Task SignOutAsync(CancellationToken cancellationToken = default);
}

public sealed record AuthenticationResult(
    bool EsExito,
    string? Error,
    string Mensaje,
    bool EstaBloqueado = false,
    bool DebeCambiarContraseña = false);
