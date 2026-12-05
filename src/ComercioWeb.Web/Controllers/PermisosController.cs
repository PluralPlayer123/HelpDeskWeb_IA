using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Permisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComercioWeb.Web.Controllers;

[TienePermiso(Permisos.CrearUsuario)]
[Authorize(Roles = "Administrador")]
public sealed class PermisosController(IPermissionService permissionService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(System.Ulid? usuarioUrlId, CancellationToken cancellationToken)
    {
        Result<PermissionAdministrationData> resultado = await permissionService.GetAdministrationDataAsync(
            usuarioUrlId,
            cancellationToken);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            return View(new PermisosViewModel { UsuarioUrlId = usuarioUrlId, Error = resultado.Mensaje });
        }

        PermissionAdministrationData data = resultado.Valor;
        if (usuarioUrlId.HasValue && data.Usuario is null)
        {
            return NotFound();
        }

        return View(new PermisosViewModel
        {
            UsuarioUrlId = usuarioUrlId,
            Permisos = data.Permisos.Select(ToViewModel).ToArray(),
            Roles = data.Roles.Select(ToViewModel).ToArray(),
            Usuario = data.Usuario is null ? null : ToViewModel(data.Usuario)
        });
    }

    private static PermisoViewModel ToViewModel(PermissionCatalogItem permiso)
    {
        return new PermisoViewModel
        {
            Nombre = permiso.Nombre,
            Descripcion = permiso.Descripcion,
            Modulo = permiso.Modulo
        };
    }

    private static RolPermisosViewModel ToViewModel(RolePermissionData rol)
    {
        return new RolPermisosViewModel
        {
            Nombre = rol.Nombre,
            Permisos = rol.Permisos.Select(ToViewModel).ToArray()
        };
    }

    private static UsuarioPermisosViewModel ToViewModel(UserPermissionData usuario)
    {
        return new UsuarioPermisosViewModel
        {
            UrlId = usuario.UrlId,
            NombreUsuario = usuario.NombreUsuario,
            Correo = usuario.Correo,
            Permisos = usuario.Permisos.Select(permiso => new PermisoUsuarioViewModel
            {
                Nombre = permiso.Nombre,
                Descripcion = permiso.Descripcion,
                Modulo = permiso.Modulo,
                EsDirecto = permiso.EsDirecto,
                Roles = permiso.Roles
            }).ToArray()
        };
    }
}
