using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Interceptors;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ComercioWeb.Datos;

public static class DependencyInjection
{
    public static IServiceCollection AddDatos(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<AuditoriaInterceptor>();
        services.AddDbContext<ComercioWebDbContext>((serviceProvider, options) =>
        {
            string connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("No se configuró ConnectionStrings:Default.");
            AuditoriaInterceptor interceptor = serviceProvider.GetRequiredService<AuditoriaInterceptor>();
            options.UseSqlServer(connectionString, sqlOptions => sqlOptions.UseCompatibilityLevel(160));
            options.AddInterceptors(interceptor);
        });

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IComentarioRepository, ComentarioRepository>();
        services.AddScoped<ICategoríaRepository, CategoríaRepository>();
        services.AddScoped<IPrioridadRepository, PrioridadRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IUserAdministrationRepository, UserAdministrationRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        return services;
    }
}
