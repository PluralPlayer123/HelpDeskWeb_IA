using System.ComponentModel.DataAnnotations;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class AccountService(IAccountRepository accountRepository) : IAccountService
{
    public async Task<Result<AccountRegistrationResult>> RegisterAsync(
        RegisterAccountParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validacion = ValidateRegistration(parametros);
        if (validacion is not null)
        {
            return Result<AccountRegistrationResult>.Fallo(validacion.Error!, validacion.Mensaje);
        }

        string email = parametros.Email!.Trim();
        if (await accountRepository.IsEmailRegisteredAsync(email, cancellationToken))
        {
            return Result<AccountRegistrationResult>.Fallo(
                CodigosError.EmailYaRegistrado,
                "El email ya está registrado.");
        }

        AccountOperationResult operation = await accountRepository.CreateSolicitanteAsync(
            email,
            parametros.Password!,
            cancellationToken);
        if (!operation.EsExito || operation.Usuario is null)
        {
            return Result<AccountRegistrationResult>.Fallo(
                operation.Error ?? CodigosError.EmailYaRegistrado,
                operation.Mensaje);
        }

        return Result<AccountRegistrationResult>.Exito(
            new AccountRegistrationResult(operation.Usuario.Id, email),
            operation.Mensaje);
    }

    public async Task<Result> ChangePasswordAsync(
        ChangePasswordParameters parametros,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(parametros.CurrentPassword) ||
            string.IsNullOrWhiteSpace(parametros.NewPassword))
        {
            return Result.Fallo(CodigosError.PasswordObligatorio, "La contraseña actual y la nueva son obligatorias.");
        }

        Usuario? usuario = await accountRepository.GetByIdAsync(parametros.UsuarioId, cancellationToken);
        if (usuario is null)
        {
            return Result.Fallo(CodigosError.UsuarioNoEncontrado, "El usuario no existe.");
        }

        AccountOperationResult operation = await accountRepository.UpdatePasswordAsync(
            usuario,
            parametros.CurrentPassword,
            parametros.NewPassword,
            cancellationToken);
        return operation.EsExito
            ? Result.Exito(operation.Mensaje)
            : Result.Fallo(operation.Error ?? CodigosError.PasswordActualIncorrecto, operation.Mensaje);
    }

    public async Task<Result<PasswordResetRequestResult>> RequestPasswordResetAsync(
        string? email,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidEmail(email))
        {
            return Result<PasswordResetRequestResult>.Fallo(CodigosError.EmailInvalido, "El email no es válido.");
        }

        Usuario? usuario = await accountRepository.GetByEmailAsync(email!.Trim(), cancellationToken);
        if (usuario is null)
        {
            return Result<PasswordResetRequestResult>.Fallo(
                CodigosError.UsuarioNoEncontrado,
                "No existe una cuenta con ese email.");
        }

        string? token = await accountRepository.GeneratePasswordResetTokenAsync(usuario, cancellationToken);
        return token is null
            ? Result<PasswordResetRequestResult>.Fallo(CodigosError.TokenInvalido, "No se pudo generar el token.")
            : Result<PasswordResetRequestResult>.Exito(new PasswordResetRequestResult(usuario.Email!, token));
    }

    public async Task<Result> ResetPasswordAsync(
        ResetPasswordParameters parametros,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidEmail(parametros.Email) || string.IsNullOrWhiteSpace(parametros.Token) ||
            string.IsNullOrWhiteSpace(parametros.NewPassword))
        {
            return Result.Fallo(CodigosError.TokenInvalido, "Los datos de recuperación no son válidos.");
        }

        Usuario? usuario = await accountRepository.GetByEmailAsync(parametros.Email!.Trim(), cancellationToken);
        if (usuario is null)
        {
            return Result.Fallo(CodigosError.UsuarioNoEncontrado, "El usuario no existe.");
        }

        AccountOperationResult operation = await accountRepository.ResetPasswordAsync(
            usuario,
            parametros.Token,
            parametros.NewPassword,
            cancellationToken);
        return operation.EsExito
            ? Result.Exito(operation.Mensaje)
            : Result.Fallo(operation.Error ?? CodigosError.TokenInvalido, operation.Mensaje);
    }

    private static Result? ValidateRegistration(RegisterAccountParameters parametros)
    {
        if (!IsValidEmail(parametros.Email))
        {
            return Result.Fallo(CodigosError.EmailInvalido, "El email no es válido.");
        }

        return string.IsNullOrWhiteSpace(parametros.Password)
            ? Result.Fallo(CodigosError.PasswordObligatorio, "El password es obligatorio.")
            : null;
    }

    private static bool IsValidEmail(string? email)
    {
        return !string.IsNullOrWhiteSpace(email) &&
            new EmailAddressAttribute().IsValid(email.Trim());
    }
}
