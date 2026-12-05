using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class SecurityStampConfiguration(IConfiguration configuration) : IConfigureOptions<SecurityStampValidatorOptions>
{
    private const int DefaultValidationIntervalMinutes = 5;
    private const string ValidationIntervalConfigurationKey = "Authentication:Cookie:SecurityStampValidationMinutes";

    public void Configure(SecurityStampValidatorOptions options)
    {
        int intervalMinutes = configuration.GetValue<int?>(ValidationIntervalConfigurationKey)
            ?? DefaultValidationIntervalMinutes;
        if (intervalMinutes <= 0)
        {
            throw new InvalidOperationException("El intervalo de revalidación de SecurityStamp debe ser mayor que cero.");
        }

        options.ValidationInterval = TimeSpan.FromMinutes(intervalMinutes);
    }
}
