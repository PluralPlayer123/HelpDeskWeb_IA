using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class PermisoPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider = new(options);

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(TienePermisoAttribute.PolicyPrefix, StringComparison.Ordinal))
        {
            return _fallbackPolicyProvider.GetPolicyAsync(policyName);
        }

        string permiso = policyName[TienePermisoAttribute.PolicyPrefix.Length..];
        if (string.IsNullOrWhiteSpace(permiso))
        {
            return Task.FromResult<AuthorizationPolicy?>(null);
        }

        AuthorizationPolicy policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new TienePermisoAuthorizationHandler.PermissionRequirement(permiso))
            .Build();
        return Task.FromResult<AuthorizationPolicy?>(policy);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
    {
        return _fallbackPolicyProvider.GetDefaultPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
    {
        return _fallbackPolicyProvider.GetFallbackPolicyAsync();
    }
}
