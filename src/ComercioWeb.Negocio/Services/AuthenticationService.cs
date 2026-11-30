using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class AuthenticationService(
    IAccountRepository accountRepository,
    IAuthenticationProvider authenticationProvider) : IAuthenticationService
{
    public async Task<Result<AuthenticationServiceResult>> SignInAsync(
        SignInParameters parametros,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(parametros.Email) || string.IsNullOrWhiteSpace(parametros.Password))
        {
            return Result<AuthenticationServiceResult>.Fallo(
                CodigosError.CredencialesInvalidas,
                "El email y el password son obligatorios.");
        }

        Usuario? usuario = await accountRepository.GetByEmailAsync(parametros.Email.Trim(), cancellationToken);
        if (usuario is null)
        {
            return Result<AuthenticationServiceResult>.Fallo(
                CodigosError.CredencialesInvalidas,
                "El email o password no son correctos.");
        }

        AuthenticationResult authentication = await authenticationProvider.SignInAsync(
            usuario,
            parametros.Password,
            parametros.Recordarme,
            cancellationToken);
        if (!authentication.EsExito)
        {
            return Result<AuthenticationServiceResult>.Fallo(
                authentication.Error ?? CodigosError.CredencialesInvalidas,
                authentication.Mensaje);
        }

        return Result<AuthenticationServiceResult>.Exito(
            new AuthenticationServiceResult(
                authentication.DebeCambiarContraseña,
                authentication.EstaBloqueado),
            authentication.Mensaje);
    }

    public async Task<Result> SignOutAsync(CancellationToken cancellationToken = default)
    {
        await authenticationProvider.SignOutAsync(cancellationToken);
        return Result.Exito("La sesión se cerró correctamente.");
    }
}
