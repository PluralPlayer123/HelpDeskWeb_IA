using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IUserAdministrationService
{
    Task<Result<UserRolesData>> GetUserRolesAsync(
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken = default);

    Task<Result> SetUserRoleAsync(
        UserRoleOperation operation,
        CancellationToken cancellationToken = default);

    Task<Result<PagedResult<AdministrationUserData>>> GetUsersPageAsync(
        UsersAdministrationQuery query,
        CancellationToken cancellationToken = default);

    Task<Result<UserAdministrationResult>> CreateAsync(
        CreateUserParameters parametros,
        CancellationToken cancellationToken = default);
}

public sealed record CreateUserParameters(string? Email, string? Role, string? TemporaryPassword);

public sealed record UserAdministrationResult(int UsuarioId, string Email, string Role);
