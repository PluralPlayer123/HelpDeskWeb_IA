using ComercioWeb.Entidades;
using ComercioWeb.Datos.Context;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ComercioWeb.Datos.Repositories;

public sealed class UserAdministrationRepository(
    UserManager<Usuario> userManager,
    ComercioWebDbContext context)
    : IUserAdministrationRepository
{
    private const string AdministratorRole = "Administrador";

    public async Task<UserRolesData?> GetUserRolesAsync(
        System.Ulid usuarioUrlId,
        CancellationToken cancellationToken = default)
    {
        Usuario? usuario = await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.UrlId == usuarioUrlId, cancellationToken);
        if (usuario is null)
        {
            return null;
        }

        IList<string> roles = await userManager.GetRolesAsync(usuario);
        return new UserRolesData(
            usuario.UrlId,
            usuario.Email ?? string.Empty,
            usuario.UserName ?? string.Empty,
            roles.Order(StringComparer.Ordinal).ToArray());
    }

    public async Task<UserRoleOperationResult> SetUserRoleAsync(
        UserRoleOperation operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);
        try
        {
            UserRoleOperationResult? failure = await SetUserRoleWithinTransactionAsync(operation, cancellationToken);
            if (failure is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return failure;
            }

            await transaction.CommitAsync(cancellationToken);
            return new UserRoleOperationResult(true, null, "La asignación del rol se actualizó correctamente.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<PagedResult<AdministrationUserData>> GetUsersPageAsync(
        UsersAdministrationQuery query,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Usuario> usuarios = context.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string busqueda = query.Search.Trim().ToUpperInvariant();
            usuarios = usuarios.Where(usuario =>
                (usuario.Email != null && usuario.Email.ToUpper().Contains(busqueda))
                || (usuario.UserName != null && usuario.UserName.ToUpper().Contains(busqueda)));
        }

        IOrderedQueryable<Usuario> usuariosOrdenados = usuarios
            .OrderBy(usuario => usuario.Email)
            .ThenBy(usuario => usuario.UserName)
            .ThenBy(usuario => usuario.UrlId);
        int totalCount = await usuariosOrdenados.CountAsync(cancellationToken);
        List<AdministrationUserData> items = await usuariosOrdenados
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(usuario => new AdministrationUserData(
                usuario.UrlId,
                usuario.Email ?? string.Empty,
                usuario.UserName ?? string.Empty))
            .ToListAsync(cancellationToken);
        return new PagedResult<AdministrationUserData>(items, query.PageNumber, pageSize, totalCount);
    }

    public async Task<bool> IsEmailRegisteredAsync(string email, CancellationToken cancellationToken = default)
    {
        return await userManager.FindByEmailAsync(email) is not null;
    }

    public async Task<UserAdministrationOperationResult> CreateAsync(
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default)
    {
        Usuario usuario = CreateUser(email);
        IdentityResult result = await userManager.CreateAsync(usuario, password);
        if (!result.Succeeded)
        {
            return new UserAdministrationOperationResult(false, GetFirstError(result), "No se pudo crear la cuenta.");
        }

        IdentityResult roleResult = await userManager.AddToRoleAsync(usuario, role);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(usuario);
            return new UserAdministrationOperationResult(false, GetFirstError(roleResult), "No se pudo asignar el rol.");
        }

        return new UserAdministrationOperationResult(true, null, "La cuenta se creó correctamente.", usuario);
    }

    private async Task<UserRoleOperationResult?> SetUserRoleWithinTransactionAsync(
        UserRoleOperation operation,
        CancellationToken cancellationToken)
    {
        Rol? rol = await context.Roles
            .FromSqlInterpolated($"SELECT * FROM [AspNetRoles] WITH (UPDLOCK, HOLDLOCK) WHERE [Name] = {operation.Rol}")
            .SingleOrDefaultAsync(cancellationToken);
        if (rol is null)
        {
            return RoleOperationFailure(CodigosError.RolAdministracionNoEncontrado, "No se encontró el rol solicitado.");
        }

        Usuario? usuario = await context.Users
            .SingleOrDefaultAsync(item => item.UrlId == operation.UsuarioUrlId, cancellationToken);
        if (usuario is null)
        {
            return RoleOperationFailure(CodigosError.UsuarioAdministracionNoEncontrado, "No se encontró el usuario solicitado.");
        }

        bool yaAsignado = await userManager.IsInRoleAsync(usuario, operation.Rol);
        if (yaAsignado == operation.Asignar)
        {
            return null;
        }

        if (!operation.Asignar && operation.Rol == AdministratorRole)
        {
            int administradores = await context.UserRoles
                .CountAsync(asignacion => asignacion.RoleId == rol.Id, cancellationToken);
            if (administradores <= 1)
            {
                return RoleOperationFailure(
                    CodigosError.UltimoAdministrador,
                    "No se puede quitar el rol al último administrador.");
            }
        }

        IdentityResult resultado = operation.Asignar
            ? await userManager.AddToRoleAsync(usuario, operation.Rol)
            : await userManager.RemoveFromRoleAsync(usuario, operation.Rol);
        return resultado.Succeeded
            ? null
            : RoleOperationFailure(
                resultado.Errors.FirstOrDefault()?.Code ?? CodigosError.RolAdministracionNoPermitido,
                "No se pudo actualizar la asignación del rol.");
    }

    private static UserRoleOperationResult RoleOperationFailure(string codigo, string mensaje)
    {
        return new UserRoleOperationResult(false, codigo, mensaje);
    }

    private static Usuario CreateUser(string email)
    {
        return new Usuario
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            UrlId = System.Ulid.NewUlid(),
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow,
            EstaEliminado = false,
            DebeCambiarContraseña = true
        };
    }

    private static string? GetFirstError(IdentityResult result)
    {
        return result.Errors.FirstOrDefault()?.Code;
    }
}
