using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class PermissionService(IPermissionRepository permissionRepository) : IPermissionService
{
    public async Task<Result<PermissionAdministrationData>> GetAdministrationDataAsync(
        System.Ulid? usuarioUrlId,
        CancellationToken cancellationToken = default)
    {
        PermissionAdministrationData data = await permissionRepository.GetAdministrationDataAsync(
            usuarioUrlId,
            cancellationToken);
        return Result<PermissionAdministrationData>.Exito(data);
    }

    public async Task<Result<IReadOnlyCollection<string>>> GetPermissionsAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0)
        {
            return Result<IReadOnlyCollection<string>>.Exito([]);
        }

        IReadOnlyCollection<string> permisos = await permissionRepository.GetPermissionsAsync(
            usuarioId,
            cancellationToken);
        return Result<IReadOnlyCollection<string>>.Exito(permisos);
    }

    public async Task<Result<bool>> HasPermissionAsync(
        int usuarioId,
        string permiso,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0 || string.IsNullOrWhiteSpace(permiso))
        {
            return Result<bool>.Exito(false);
        }

        IReadOnlyCollection<string> permisos = await permissionRepository.GetPermissionsAsync(
            usuarioId,
            cancellationToken);
        return Result<bool>.Exito(permisos.Contains(permiso, StringComparer.Ordinal));
    }

    public async Task<Result<PermissionSeedResult>> EnsureAuthorizationDataAsync(
        CancellationToken cancellationToken = default)
    {
        PermissionRepositorySeedResult resultado = await permissionRepository.EnsureAuthorizationDataAsync(
            Permisos.Todos
                .Select(permiso => new PermissionSeedItem(permiso.Nombre, permiso.Descripcion, permiso.Modulo))
                .ToArray(),
            cancellationToken);

        return Result<PermissionSeedResult>.Exito(
            new PermissionSeedResult(
                resultado.RolesCreated,
                resultado.PermissionsCreated,
                resultado.AssignmentsCreated));
    }
}
