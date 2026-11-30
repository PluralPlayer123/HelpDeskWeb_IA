using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class CookieConfiguration(IConfiguration configuration) : IConfigureOptions<CookieAuthenticationOptions>
{
    public void Configure(CookieAuthenticationOptions options)
    {
        IConfigurationSection section = configuration.GetSection("Authentication:Cookie");
        int sessionHours = section.GetValue<int?>("SessionHours") ?? 12;
        int rememberDays = section.GetValue<int?>("RememberDays") ?? 30;

        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/AccesoDenegado/Index";
        options.ExpireTimeSpan = TimeSpan.FromHours(sessionHours);
        options.SlidingExpiration = true;
        options.Events.OnSigningIn = context =>
        {
            bool recordarme = context.Properties.IsPersistent;
            context.Properties.ExpiresUtc = DateTimeOffset.UtcNow.Add(
                recordarme ? TimeSpan.FromDays(rememberDays) : TimeSpan.FromHours(sessionHours));
            return Task.CompletedTask;
        };
    }
}
