using System.ComponentModel.DataAnnotations;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class UserAdministrationService(IUserAdministrationRepository userAdministrationRepository)
    : IUserAdministrationService
{
    private const int PageSize = 10;
    private const string ApplicantRole = "Solicitante";
    private const string AgentRole = "Agente";
    private const string AdministratorRole = "Administrador";

    public async Task<Result<UserRolesData>> GetUserRolesAsync(
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken = default)
    {
        UserRolesData? usuario = await userAdministrationRepository.GetUserRolesAsync(usuarioUrlId, cancellationToken);
        return usuario is null
            ? Result<UserRolesData>.Fallo(
                CodigosError.UsuarioAdministracionNoEncontrado,
                "No se encontró el usuario solicitado.")
            : Result<UserRolesData>.Exito(usuario);
    }

    public async Task<Result> SetUserRoleAsync(
        UserRoleOperation operation,
        CancellationToken cancellationToken = default)
    {
        if (!IsAssignableRole(operation.Rol))
        {
            return Result.Fallo(CodigosError.RolAdministracionNoPermitido, "El rol seleccionado no está permitido.");
        }

        UserRoleOperationResult resultado = await userAdministrationRepository.SetUserRoleAsync(
            operation,
            cancellationToken);
        return resultado.EsExito
            ? Result.Exito(resultado.Mensaje)
            : Result.Fallo(resultado.Error ?? CodigosError.UsuarioAdministracionNoEncontrado, resultado.Mensaje);
    }

    public async Task<Result<PagedResult<AdministrationUserData>>> GetUsersPageAsync(
        UsersAdministrationQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
        {
            return Result<PagedResult<AdministrationUserData>>.Fallo(
                CodigosError.PaginaInvalida,
                "El número de página debe ser mayor que cero.");
        }

        UsersAdministrationQuery normalizedQuery = query with { Search = query.Search?.Trim() };
        PagedResult<AdministrationUserData> page = await userAdministrationRepository.GetUsersPageAsync(
            normalizedQuery,
            PageSize,
            cancellationToken);
        return Result<PagedResult<AdministrationUserData>>.Exito(page);
    }

    public async Task<Result<UserAdministrationResult>> CreateAsync(
        CreateUserParameters parametros,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidEmail(parametros.Email))
        {
            return Result<UserAdministrationResult>.Fallo(CodigosError.EmailInvalido, "El email no es válido.");
        }

        if (!IsCreatableRole(parametros.Role))
        {
            return Result<UserAdministrationResult>.Fallo(
                CodigosError.RolNoPermitido,
                "Solo se pueden crear usuarios Solicitante o Agente.");
        }

        if (string.IsNullOrWhiteSpace(parametros.TemporaryPassword))
        {
            return Result<UserAdministrationResult>.Fallo(
                CodigosError.PasswordObligatorio,
                "La contraseña temporal es obligatoria.");
        }

        string email = parametros.Email!.Trim();
        if (await userAdministrationRepository.IsEmailRegisteredAsync(email, cancellationToken))
        {
            return Result<UserAdministrationResult>.Fallo(CodigosError.EmailYaRegistrado, "El email ya está registrado.");
        }

        UserAdministrationOperationResult operation = await userAdministrationRepository.CreateAsync(
            email,
            parametros.TemporaryPassword,
            parametros.Role!,
            cancellationToken);
        if (!operation.EsExito || operation.Usuario is null)
        {
            return Result<UserAdministrationResult>.Fallo(
                operation.Error ?? CodigosError.UsuarioNoEncontrado,
                operation.Mensaje);
        }

        return Result<UserAdministrationResult>.Exito(
            new UserAdministrationResult(operation.Usuario.Id, email, parametros.Role!),
            operation.Mensaje);
    }

    private static bool IsValidEmail(string? email)
    {
        return !string.IsNullOrWhiteSpace(email) && new EmailAddressAttribute().IsValid(email.Trim());
    }

    private static bool IsCreatableRole(string? role)
    {
        return role is ApplicantRole or AgentRole;
    }

    private static bool IsAssignableRole(string? role)
    {
        return role is ApplicantRole or AgentRole or AdministratorRole;
    }
}
