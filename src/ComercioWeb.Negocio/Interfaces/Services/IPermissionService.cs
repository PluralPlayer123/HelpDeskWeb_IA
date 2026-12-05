using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IPermissionService
{
    Task<Result<PermissionAdministrationData>> GetAdministrationDataAsync(
        System.Ulid? usuarioUrlId,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyCollection<string>>> GetPermissionsAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> HasPermissionAsync(
        int usuarioId,
        string permiso,
        CancellationToken cancellationToken = default);

    Task<Result<PermissionSeedResult>> EnsureAuthorizationDataAsync(
        CancellationToken cancellationToken = default);
}

public sealed record PermissionSeedResult(int RolesCreated, int PermissionsCreated, int AssignmentsCreated);
