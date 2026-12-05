using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class UsuarioRepository(ComercioWebDbContext context) : IUsuarioRepository
{
    public Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Users.SingleOrDefaultAsync(
            usuario => usuario.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<TicketRecipientData>> GetTicketRecipientsAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Users
            .AsNoTracking()
            .Where(usuario => context.UserRoles
                .Where(asignacion => asignacion.UserId == usuario.Id)
                .Join(context.Roles, asignacion => asignacion.RoleId, rol => rol.Id, (_, rol) => rol.Name)
                .Any(nombreRol => nombreRol == "Administrador" || nombreRol == "Agente"))
            .OrderBy(usuario => usuario.UserName)
            .ThenBy(usuario => usuario.UrlId)
            .Select(usuario => new TicketRecipientData(usuario.Id, usuario.UrlId, usuario.UserName ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketRecipientData?> GetTicketRecipientByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        return await context.Users
            .AsNoTracking()
            .Where(usuario => usuario.UrlId == urlId)
            .Where(usuario => context.UserRoles
                .Where(asignacion => asignacion.UserId == usuario.Id)
                .Join(context.Roles, asignacion => asignacion.RoleId, rol => rol.Id, (_, rol) => rol.Name)
                .Any(nombreRol => nombreRol == "Administrador" || nombreRol == "Agente"))
            .Select(usuario => new TicketRecipientData(usuario.Id, usuario.UrlId, usuario.UserName ?? string.Empty))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
