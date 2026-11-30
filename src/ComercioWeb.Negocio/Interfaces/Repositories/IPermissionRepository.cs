namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IPermissionRepository
{
    Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<PermissionRepositorySeedResult> EnsureAuthorizationDataAsync(
        IReadOnlyCollection<PermissionSeedItem> permisos,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default);
}

public sealed record PermissionSeedItem(string Nombre, string Descripcion, string Modulo);

public sealed record PermissionRepositorySeedResult(int RolesCreated, int PermissionsCreated, int AssignmentsCreated);
