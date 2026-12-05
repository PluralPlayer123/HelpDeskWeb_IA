using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Seed;
using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class PermissionRepository(
    ComercioWebDbContext context,
    RoleManager<Rol> roleManager) : IPermissionRepository
{
    public async Task<PermissionAdministrationData> GetAdministrationDataAsync(
        System.Ulid? usuarioUrlId,
        CancellationToken cancellationToken = default)
    {
        List<PermissionCatalogItem> permisos = await GetPermissionCatalogAsync(cancellationToken);
        RolePermissionData[] roles = await GetRolePermissionDataAsync(cancellationToken);
        UserPermissionData? usuario = usuarioUrlId.HasValue
            ? await GetUserPermissionDataAsync(usuarioUrlId.Value, cancellationToken)
            : null;

        return new PermissionAdministrationData(permisos, roles, usuario);
    }

    public async Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        List<string> permisosPorRol = await context.UserRoles
            .Where(userRole => userRole.UserId == usuarioId)
            .Join(
                context.RolPermisos,
                userRole => userRole.RoleId,
                rolPermiso => rolPermiso.RolId,
                (_, rolPermiso) => rolPermiso.PermisoId)
            .Join(
                context.Permisos,
                permisoId => permisoId,
                permiso => permiso.Id,
                (_, permiso) => permiso.Nombre)
            .ToListAsync(cancellationToken);

        List<string> permisosDirectos = await context.UsuarioPermisos
            .Where(usuarioPermiso => usuarioPermiso.UsuarioId == usuarioId)
            .Join(
                context.Permisos,
                usuarioPermiso => usuarioPermiso.PermisoId,
                permiso => permiso.Id,
                (_, permiso) => permiso.Nombre)
            .ToListAsync(cancellationToken);

        return permisosPorRol
            .Concat(permisosDirectos)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private async Task<UserPermissionData?> GetUserPermissionDataAsync(
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken)
    {
        var usuario = await context.Users
            .AsNoTracking()
            .Where(item => item.UrlId == usuarioUrlId)
            .Select(item => new { item.Id, item.UrlId, item.UserName, item.Email })
            .SingleOrDefaultAsync(cancellationToken);
        if (usuario is null)
        {
            return null;
        }

        var permisosHeredados = await GetInheritedPermissionDataAsync(usuario.Id, cancellationToken);
        List<PermissionCatalogItem> permisosDirectos = await GetDirectPermissionDataAsync(usuario.Id, cancellationToken);
        UserPermissionItem[] permisosUsuario = MapUserPermissions(permisosHeredados, permisosDirectos);

        return new UserPermissionData(
            usuario.UrlId,
            usuario.UserName ?? string.Empty,
            usuario.Email ?? string.Empty,
            permisosUsuario);
    }

    private async Task<List<PermissionCatalogItem>> GetPermissionCatalogAsync(CancellationToken cancellationToken)
    {
        return await context.Permisos
            .AsNoTracking()
            .OrderBy(permiso => permiso.Modulo)
            .ThenBy(permiso => permiso.Nombre)
            .Select(permiso => new PermissionCatalogItem(permiso.Nombre, permiso.Descripcion, permiso.Modulo))
            .ToListAsync(cancellationToken);
    }

    private async Task<RolePermissionData[]> GetRolePermissionDataAsync(CancellationToken cancellationToken)
    {
        List<string> roles = await context.Roles
            .AsNoTracking()
            .OrderBy(rol => rol.Name)
            .Select(rol => rol.Name ?? string.Empty)
            .ToListAsync(cancellationToken);
        var permisos = await context.RolPermisos
            .AsNoTracking()
            .Join(context.Roles, asignacion => asignacion.RolId, rol => rol.Id,
                (asignacion, rol) => new { asignacion.PermisoId, NombreRol = rol.Name })
            .Join(context.Permisos, asignacion => asignacion.PermisoId, permiso => permiso.Id,
                (asignacion, permiso) => new
                {
                    Rol = asignacion.NombreRol ?? string.Empty,
                    Permiso = new PermissionCatalogItem(permiso.Nombre, permiso.Descripcion, permiso.Modulo)
                })
            .ToListAsync(cancellationToken);

        return roles.Select(nombre => new RolePermissionData(
                nombre,
                permisos
                    .Where(asignacion => asignacion.Rol == nombre)
                    .Select(asignacion => asignacion.Permiso)
                    .OrderBy(permiso => permiso.Modulo)
                    .ThenBy(permiso => permiso.Nombre)
                    .ToArray()))
            .ToArray();
    }

    private async Task<List<PermissionCatalogItem>> GetDirectPermissionDataAsync(
        int usuarioId,
        CancellationToken cancellationToken)
    {
        return await context.UsuarioPermisos
            .AsNoTracking()
            .Where(asignacion => asignacion.UsuarioId == usuarioId)
            .Join(context.Permisos, asignacion => asignacion.PermisoId, permiso => permiso.Id,
                (_, permiso) => new PermissionCatalogItem(permiso.Nombre, permiso.Descripcion, permiso.Modulo))
            .ToListAsync(cancellationToken);
    }

    private async Task<List<(string Nombre, string Descripcion, string Modulo, string Rol)>> GetInheritedPermissionDataAsync(
        int usuarioId,
        CancellationToken cancellationToken)
    {
        var permisos = await context.UserRoles
            .AsNoTracking()
            .Where(asignacion => asignacion.UserId == usuarioId)
            .Join(context.Roles, asignacion => asignacion.RoleId, rol => rol.Id,
                (asignacion, rol) => new { rol.Name, rol.Id })
            .Join(context.RolPermisos, rol => rol.Id, asignacion => asignacion.RolId,
                (rol, asignacion) => new { rol.Name, asignacion.PermisoId })
            .Join(context.Permisos, asignacion => asignacion.PermisoId, permiso => permiso.Id,
                (asignacion, permiso) => new
                {
                    permiso.Nombre,
                    permiso.Descripcion,
                    permiso.Modulo,
                    Rol = asignacion.Name ?? string.Empty
                })
            .ToListAsync(cancellationToken);
        return permisos.Select(permiso => (permiso.Nombre, permiso.Descripcion, permiso.Modulo, permiso.Rol)).ToList();
    }

    private static UserPermissionItem[] MapUserPermissions(
        IReadOnlyCollection<(string Nombre, string Descripcion, string Modulo, string Rol)> permisosHeredados,
        IReadOnlyCollection<PermissionCatalogItem> permisosDirectos)
    {
        return permisosHeredados
            .Select(asignacion => (asignacion.Nombre, asignacion.Descripcion, asignacion.Modulo))
            .Concat(permisosDirectos.Select(permiso => (permiso.Nombre, permiso.Descripcion, permiso.Modulo)))
            .Distinct()
            .Select(permiso => new UserPermissionItem(
                permiso.Nombre,
                permiso.Descripcion,
                permiso.Modulo,
                permisosDirectos.Any(directo => directo.Nombre == permiso.Nombre),
                permisosHeredados
                    .Where(asignacion => asignacion.Nombre == permiso.Nombre)
                    .Select(asignacion => asignacion.Rol)
                    .Distinct(StringComparer.Ordinal)
                    .Order(StringComparer.Ordinal)
                    .ToArray()))
            .OrderBy(permiso => permiso.Modulo)
            .ThenBy(permiso => permiso.Nombre)
            .ToArray();
    }

    public async Task<PermissionRepositorySeedResult> EnsureAuthorizationDataAsync(
        IReadOnlyCollection<PermissionSeedItem> permisos,
        CancellationToken cancellationToken = default)
    {
        (Dictionary<string, Rol> roles, int rolesCreated) = await EnsureRolesAsync(cancellationToken);
        (Dictionary<string, Permiso> permissions, int permissionsCreated) =
            await EnsurePermissionsAsync(permisos, cancellationToken);
        (HashSet<int> changedRoleIds, int assignmentsCreated) = await EnsureRolePermissionsAsync(
            roles.Values,
            permissions.Values,
            cancellationToken);
        await UpdateSecurityStampsAsync(changedRoleIds, cancellationToken);

        return new PermissionRepositorySeedResult(rolesCreated, permissionsCreated, assignmentsCreated);
    }

    private async Task<(Dictionary<string, Rol> Roles, int Created)> EnsureRolesAsync(
        CancellationToken cancellationToken)
    {
        Dictionary<string, Rol> rolesByName = [];
        int rolesCreated = 0;
        foreach (string roleName in AuthorizationSeed.Roles)
        {
            Rol? role = await roleManager.FindByNameAsync(roleName);
            if (role is null)
            {
                role = await CreateRoleAsync(roleName);
                rolesCreated++;
            }

            rolesByName[roleName] = role;
        }

        return (rolesByName, rolesCreated);
    }

    private async Task<Rol> CreateRoleAsync(string roleName)
    {
        var role = new Rol
        {
            Name = roleName,
            NormalizedName = roleName.ToUpperInvariant(),
            UrlId = System.Ulid.NewUlid(),
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow,
            EstaEliminado = false
        };
        IdentityResult result = await roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"No se pudo crear el rol '{roleName}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }

        return role;
    }

    private async Task<(Dictionary<string, Permiso> Permissions, int Created)> EnsurePermissionsAsync(
        IReadOnlyCollection<PermissionSeedItem> permissions,
        CancellationToken cancellationToken)
    {
        Dictionary<string, Permiso> permissionsByName = [];
        int permissionsCreated = 0;
        foreach (PermissionSeedItem item in permissions)
        {
            Permiso? permission = await context.Permisos
                .SingleOrDefaultAsync(permission => permission.Nombre == item.Nombre, cancellationToken);
            if (permission is null)
            {
                permission = new Permiso
                {
                    Nombre = item.Nombre,
                    Descripcion = item.Descripcion,
                    Modulo = item.Modulo
                };
                context.Permisos.Add(permission);
                permissionsCreated++;
            }
            else if (permission.Descripcion != item.Descripcion || permission.Modulo != item.Modulo)
            {
                permission.Descripcion = item.Descripcion;
                permission.Modulo = item.Modulo;
            }

            permissionsByName[item.Nombre] = permission;
        }

        await context.SaveChangesAsync(cancellationToken);
        return (permissionsByName, permissionsCreated);
    }

    private async Task<(HashSet<int> ChangedRoleIds, int Created)> EnsureRolePermissionsAsync(
        IEnumerable<Rol> roles,
        IEnumerable<Permiso> permissions,
        CancellationToken cancellationToken)
    {
        HashSet<int> changedRoleIds = [];
        int assignmentsCreated = 0;
        foreach (Rol role in roles)
        {
            (bool changed, int created) = await EnsureRolePermissionAssignmentsAsync(
                role,
                permissions,
                cancellationToken);
            if (changed)
            {
                changedRoleIds.Add(role.Id);
            }

            assignmentsCreated += created;
        }

        await context.SaveChangesAsync(cancellationToken);
        return (changedRoleIds, assignmentsCreated);
    }

    private async Task<(bool Changed, int Created)> EnsureRolePermissionAssignmentsAsync(
        Rol role,
        IEnumerable<Permiso> permissions,
        CancellationToken cancellationToken)
    {
        bool changed = false;
        int created = 0;
        foreach (Permiso permission in permissions)
        {
            if (!ShouldAssignPermission(role, permission) || await RolePermissionExistsAsync(
                    role.Id,
                    permission.Id,
                    cancellationToken))
            {
                continue;
            }

            context.RolPermisos.Add(new RolPermiso { RolId = role.Id, PermisoId = permission.Id });
            changed = true;
            created++;
        }

        return (changed, created);
    }

    private static bool ShouldAssignPermission(Rol role, Permiso permission)
    {
        if (permission.Nombre == Permisos.RegistrarCuenta)
        {
            return false;
        }

        if (permission.Nombre == Permisos.CrearUsuario
            || permission.Nombre == Permisos.Tickets.Editar
            || permission.Nombre == Permisos.Tickets.Eliminar)
        {
            return role.Name == "Administrador";
        }

        return true;
    }

    private Task<bool> RolePermissionExistsAsync(
        int roleId,
        int permissionId,
        CancellationToken cancellationToken)
    {
        return context.RolPermisos.AnyAsync(
            rolePermission => rolePermission.RolId == roleId && rolePermission.PermisoId == permissionId,
            cancellationToken);
    }

    private async Task UpdateSecurityStampsAsync(
        IReadOnlySet<int> changedRoleIds,
        CancellationToken cancellationToken)
    {
        if (changedRoleIds.Count == 0)
        {
            return;
        }

        List<int> userIds = await context.UserRoles
            .Where(userRole => changedRoleIds.Contains(userRole.RoleId))
            .Select(userRole => userRole.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        List<Usuario> usuarios = await context.Users
            .Where(usuario => userIds.Contains(usuario.Id))
            .ToListAsync(cancellationToken);
        foreach (Usuario usuario in usuarios)
        {
            usuario.SecurityStamp = Guid.NewGuid().ToString();
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
