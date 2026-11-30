using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IAccountService
{
    Task<Result<AccountRegistrationResult>> RegisterAsync(
        RegisterAccountParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(
        ChangePasswordParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result<PasswordResetRequestResult>> RequestPasswordResetAsync(
        string? email,
        CancellationToken cancellationToken = default);

    Task<Result> ResetPasswordAsync(
        ResetPasswordParameters parametros,
        CancellationToken cancellationToken = default);
}

public sealed record RegisterAccountParameters(string? Email, string? Password);

public sealed record AccountRegistrationResult(int UsuarioId, string Email);

public sealed record ChangePasswordParameters(
    int UsuarioId,
    string? CurrentPassword,
    string? NewPassword);

public sealed record PasswordResetRequestResult(string Email, string? Token);

public sealed record ResetPasswordParameters(
    string? Email,
    string? Token,
    string? NewPassword);
