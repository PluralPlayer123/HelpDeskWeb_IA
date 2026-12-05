using System.Security.Claims;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class PermissionClaimsPrincipalFactory(
    UserManager<Usuario> userManager,
    RoleManager<Rol> roleManager,
    IOptions<IdentityOptions> optionsAccessor,
    IPermissionService permissionService) : UserClaimsPrincipalFactory<Usuario, Rol>(userManager, roleManager, optionsAccessor)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Usuario usuario)
    {
        ClaimsIdentity identity = await base.GenerateClaimsAsync(usuario);
        var resultado = await permissionService.GetPermissionsAsync(usuario.Id);
        if (!resultado.EsExito || resultado.Valor is null)
        {
            throw new InvalidOperationException("No se pudieron cargar los permisos del usuario.");
        }

        foreach (string permiso in resultado.Valor)
        {
            identity.AddClaim(new Claim(TienePermisoAuthorizationHandler.ClaimType, permiso));
        }

        return identity;
    }
}
