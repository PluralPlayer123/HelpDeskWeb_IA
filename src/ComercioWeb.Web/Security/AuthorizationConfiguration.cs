using ComercioWeb.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace ComercioWeb.Web.Security;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddPermissionAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });
        services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, TienePermisoAuthorizationHandler>();
        services.AddScoped<IAuthorizationHandler, TicketAuthorization>();
        services.AddScoped<IUserClaimsPrincipalFactory<Usuario>, PermissionClaimsPrincipalFactory>();
        return services;
    }
}
