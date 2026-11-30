using ComercioWeb.Entidades;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IAccountRepository
{
    Task<AccountOperationResult> CreateSolicitanteAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default);

    Task<AccountOperationResult> UpdatePasswordAsync(
        Usuario usuario,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<AccountOperationResult> ResetPasswordAsync(
        Usuario usuario,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<string?> GeneratePasswordResetTokenAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default);
}

public sealed record AccountOperationResult(
    bool EsExito,
    string? Error,
    string Mensaje,
    Usuario? Usuario = null,
    string? Token = null);
