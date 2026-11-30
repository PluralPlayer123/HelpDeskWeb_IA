using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IAuthenticationService
{
    Task<Result<AuthenticationServiceResult>> SignInAsync(
        SignInParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result> SignOutAsync(CancellationToken cancellationToken = default);
}

public sealed record SignInParameters(string? Email, string? Password, bool Recordarme);

public sealed record AuthenticationServiceResult(
    bool DebeCambiarContraseña,
    bool EstaBloqueado);
