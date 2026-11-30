using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class PermissionRepository(
    ComercioWebDbContext context,
    RoleManager<Rol> roleManager) : IPermissionRepository
{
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

    public async Task<PermissionRepositorySeedResult> EnsureAuthorizationDataAsync(
        IReadOnlyCollection<PermissionSeedItem> permisos,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default)
    {
        int rolesCreated = 0;
        int permissionsCreated = 0;
        int assignmentsCreated = 0;

        Dictionary<string, Rol> rolesByName = [];
        foreach (string roleName in roles)
        {
            Rol? role = await roleManager.FindByNameAsync(roleName);
            if (role is null)
            {
                role = new Rol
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

                rolesCreated++;
            }

            rolesByName[roleName] = role;
        }

        Dictionary<string, Permiso> permisosByName = [];
        foreach (PermissionSeedItem item in permisos)
        {
            Permiso? permiso = await context.Permisos
                .SingleOrDefaultAsync(permiso => permiso.Nombre == item.Nombre, cancellationToken);
            if (permiso is null)
            {
                permiso = new Permiso
                {
                    Nombre = item.Nombre,
                    Descripcion = item.Descripcion,
                    Modulo = item.Modulo
                };
                context.Permisos.Add(permiso);
                permissionsCreated++;
            }
            else if (permiso.Descripcion != item.Descripcion || permiso.Modulo != item.Modulo)
            {
                permiso.Descripcion = item.Descripcion;
                permiso.Modulo = item.Modulo;
            }

            permisosByName[item.Nombre] = permiso;
        }

        await context.SaveChangesAsync(cancellationToken);

        foreach (Rol role in rolesByName.Values)
        {
            foreach (Permiso permiso in permisosByName.Values)
            {
                if (permiso.Nombre == Permisos.RegistrarCuenta)
                {
                    continue;
                }

                bool exists = await context.RolPermisos.AnyAsync(
                    rolPermiso => rolPermiso.RolId == role.Id && rolPermiso.PermisoId == permiso.Id,
                    cancellationToken);
                if (!exists)
                {
                    context.RolPermisos.Add(new RolPermiso
                    {
                        RolId = role.Id,
                        PermisoId = permiso.Id
                    });
                    assignmentsCreated++;
                }
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        return new PermissionRepositorySeedResult(rolesCreated, permissionsCreated, assignmentsCreated);
    }
}
