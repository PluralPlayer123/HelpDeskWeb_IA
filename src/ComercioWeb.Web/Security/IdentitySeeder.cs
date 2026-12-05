using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ComercioWeb.Web.Security;

public sealed class IdentitySeeder(
    UserManager<Usuario> userManager,
    IPermissionService permissionService,
    IOptions<BootstrapAdminOptions> options)
{
    private const string AdministratorRole = "Administrador";

    public Task SeedAuthorizationDataAsync(CancellationToken cancellationToken = default)
    {
        return EnsureAuthorizationDataAsync(cancellationToken);
    }

    public async Task<bool> CreateAdministratorAsync(
        string password,
        CancellationToken cancellationToken = default)
    {
        await EnsureAuthorizationDataAsync(cancellationToken);
        Usuario? usuario = await userManager.FindByEmailAsync(options.Value.Email);
        if (usuario is not null)
        {
            await EnsureAdministratorRoleAsync(usuario);
            return false;
        }

        usuario = CreateAdministrator(options.Value);
        IdentityResult result = await userManager.CreateAsync(usuario, password);
        if (!result.Succeeded)
        {
            string errorCodes = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new InvalidOperationException(
                $"No se pudo crear el administrador inicial. Identity error codes: {errorCodes}");
        }

        await EnsureAdministratorRoleAsync(usuario);
        return true;
    }

    private async Task EnsureAuthorizationDataAsync(CancellationToken cancellationToken)
    {
        var result = await permissionService.EnsureAuthorizationDataAsync(cancellationToken);
        if (!result.EsExito)
        {
            throw new InvalidOperationException("No se pudieron inicializar los roles y permisos.");
        }
    }

    private static Usuario CreateAdministrator(BootstrapAdminOptions options)
    {
        return new Usuario
        {
            UserName = options.UserName,
            Email = options.Email,
            EmailConfirmed = true,
            UrlId = System.Ulid.NewUlid(),
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow,
            EstaEliminado = false,
            DebeCambiarContraseña = false
        };
    }

    private async Task EnsureAdministratorRoleAsync(Usuario usuario)
    {
        if (await userManager.IsInRoleAsync(usuario, AdministratorRole))
        {
            return;
        }

        IdentityResult result = await userManager.AddToRoleAsync(usuario, AdministratorRole);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("No se pudo asignar el rol de administrador.");
        }
    }
}
