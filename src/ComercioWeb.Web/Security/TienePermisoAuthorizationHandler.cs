using Microsoft.AspNetCore.Authorization;

namespace ComercioWeb.Web.Security;

public sealed class TienePermisoAuthorizationHandler : AuthorizationHandler<TienePermisoAuthorizationHandler.PermissionRequirement>
{
    public const string ClaimType = "permiso";

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.HasClaim(ClaimType, requirement.Permiso))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }

    public sealed record PermissionRequirement(string Permiso) : IAuthorizationRequirement;
}
