using ComercioWeb.Web.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace ComercioWeb.Web.Tests.Security;

public sealed class SecurityStampConfigurationTests
{
    [Fact]
    public void Configure_CuandoNoHayValor_UsaCincoMinutos()
    {
        var configuration = new ConfigurationBuilder().Build();
        var options = new SecurityStampValidatorOptions();

        new SecurityStampConfiguration(configuration).Configure(options);

        Assert.Equal(TimeSpan.FromMinutes(5), options.ValidationInterval);
    }

    [Fact]
    public void Configure_CuandoHayValor_UsaElIntervaloConfigurado()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Cookie:SecurityStampValidationMinutes"] = "3"
            })
            .Build();
        var options = new SecurityStampValidatorOptions();

        new SecurityStampConfiguration(configuration).Configure(options);

        Assert.Equal(TimeSpan.FromMinutes(3), options.ValidationInterval);
    }

    [Fact]
    public void PostConfigure_ConectaElValidadorDeSecurityStamp()
    {
        var options = new CookieAuthenticationOptions();

        new PermissionCookieEvents().PostConfigure(IdentityConstants.ApplicationScheme, options);

        Assert.NotNull(options.Events.OnValidatePrincipal);
    }
}
