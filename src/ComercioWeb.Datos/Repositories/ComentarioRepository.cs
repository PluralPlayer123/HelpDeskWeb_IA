using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class ComentarioRepository(ComercioWebDbContext context) : IComentarioRepository
{
    public Task<ComentarioTicketData?> GetTicketDataAsync(
        System.Ulid ticketUrlId,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets
            .Where(ticket => ticket.UrlId == ticketUrlId)
            .Select(ticket => new ComentarioTicketData(
                ticket.Id,
                ticket.SolicitanteId,
                ticket.Estado))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<ComentarioData>> GetPageAsync(
        System.Ulid ticketUrlId,
        ComentarioQuery query,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Comentario> consulta = context.Comentarios
            .Where(comentario => context.Tickets.Any(
                ticket => ticket.Id == comentario.TicketId && ticket.UrlId == ticketUrlId));
        IOrderedQueryable<Comentario> ordenados = consulta
            .OrderByDescending(comentario => comentario.FechaCreacion)
            .ThenByDescending(comentario => comentario.Id);
        int totalCount = await ordenados.CountAsync(cancellationToken);
        List<ComentarioData> items = await ordenados
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(comentario => new ComentarioData(
                comentario.UrlId,
                comentario.Contenido,
                context.Users.Where(usuario => usuario.Id == comentario.UsuarioId)
                    .Select(usuario => usuario.UserName ?? string.Empty)
                    .SingleOrDefault()!))
            .ToListAsync(cancellationToken);
        return new PagedResult<ComentarioData>(items, query.PageNumber, pageSize, totalCount);
    }

    public async Task AddAsync(Comentario comentario, CancellationToken cancellationToken = default)
    {
        await context.Comentarios.AddAsync(comentario, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        System.Ulid ticketUrlId,
        System.Ulid comentarioUrlId,
        CancellationToken cancellationToken = default)
    {
        int? ticketId = await GetTicketIdAsync(ticketUrlId, cancellationToken);
        if (ticketId is null)
        {
            return false;
        }

        Comentario? comentario = await context.Comentarios
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(
                item => item.UrlId == comentarioUrlId && item.TicketId == ticketId.Value,
                cancellationToken);
        if (comentario is null)
        {
            return false;
        }

        if (comentario.EstaEliminado)
        {
            return true;
        }

        context.Comentarios.Remove(comentario);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task<int?> GetTicketIdAsync(System.Ulid ticketUrlId, CancellationToken cancellationToken)
    {
        return context.Tickets
            .Where(ticket => ticket.UrlId == ticketUrlId)
            .Select(ticket => (int?)ticket.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
