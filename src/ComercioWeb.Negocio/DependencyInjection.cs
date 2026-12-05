using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ComercioWeb.Negocio;

public static class DependencyInjection
{
    public static IServiceCollection AddNegocio(this IServiceCollection services)
    {
        services.AddScoped<ICategoríaService, CategoríaService>();
        services.AddScoped<IPrioridadService, PrioridadService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IComentarioService, ComentarioService>();
        services.AddScoped<ITicketOptionsService, TicketOptionsService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IUserAdministrationService, UserAdministrationService>();
        return services;
    }
}
