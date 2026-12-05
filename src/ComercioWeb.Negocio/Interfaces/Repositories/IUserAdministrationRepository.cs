using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IUserAdministrationRepository
{
    Task<UserRolesData?> GetUserRolesAsync(
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken = default);

    Task<UserRoleOperationResult> SetUserRoleAsync(
        UserRoleOperation operation,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AdministrationUserData>> GetUsersPageAsync(
        UsersAdministrationQuery query,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default);

    Task<UserAdministrationOperationResult> CreateAsync(
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default);
}

public sealed record UserAdministrationOperationResult(
    bool EsExito,
    string? Error,
    string Mensaje,
    Usuario? Usuario = null);
