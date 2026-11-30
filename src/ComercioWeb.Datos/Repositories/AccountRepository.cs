using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ComercioWeb.Datos.Repositories;

public sealed class AccountRepository(
    UserManager<Usuario> userManager) : IAccountRepository
{
    public async Task<AccountOperationResult> CreateSolicitanteAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var usuario = new Usuario
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            UrlId = System.Ulid.NewUlid(),
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow,
            EstaEliminado = false,
            DebeCambiarContraseña = false
        };

        IdentityResult result = await userManager.CreateAsync(usuario, password);
        if (!result.Succeeded)
        {
            return new AccountOperationResult(false, GetFirstError(result), "No se pudo crear la cuenta.");
        }

        IdentityResult roleResult = await userManager.AddToRoleAsync(usuario, "Solicitante");
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(usuario);
            return new AccountOperationResult(false, GetFirstError(roleResult), "No se pudo asignar el rol de la cuenta.");
        }

        return new AccountOperationResult(true, null, "La cuenta se creó correctamente.", usuario);
    }

    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return userManager.FindByIdAsync(id.ToString());
    }

    public async Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default)
    {
        return await userManager.FindByEmailAsync(email) is not null;
    }

    public async Task<AccountOperationResult> UpdatePasswordAsync(
        Usuario usuario,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        IdentityResult result = await userManager.ChangePasswordAsync(usuario, currentPassword, newPassword);
        if (result.Succeeded)
        {
            usuario.DebeCambiarContraseña = false;
            await userManager.UpdateAsync(usuario);
        }

        return ToResult(result, "La contraseña se cambió correctamente.");
    }

    public async Task<AccountOperationResult> ResetPasswordAsync(
        Usuario usuario,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        IdentityResult result = await userManager.ResetPasswordAsync(usuario, token, newPassword);
        if (result.Succeeded)
        {
            usuario.DebeCambiarContraseña = false;
            await userManager.UpdateAsync(usuario);
        }

        return ToResult(result, "La contraseña se restableció correctamente.");
    }

    public async Task<string?> GeneratePasswordResetTokenAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default)
    {
        return await userManager.GeneratePasswordResetTokenAsync(usuario);
    }

    private static AccountOperationResult ToResult(IdentityResult result, string mensaje)
    {
        return result.Succeeded
            ? new AccountOperationResult(true, null, mensaje)
            : new AccountOperationResult(false, GetFirstError(result), "No se pudo completar la operación.");
    }

    private static string? GetFirstError(IdentityResult result)
    {
        return result.Errors.FirstOrDefault()?.Code;
    }
}
