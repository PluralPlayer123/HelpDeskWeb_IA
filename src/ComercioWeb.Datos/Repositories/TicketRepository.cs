using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class TicketRepository(ComercioWebDbContext context) : ITicketRepository
{
    public async Task<PagedResult<TicketListItemData>> GetPageAsync(
        TicketsQuery query,
        int? solicitanteId,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = context.Tickets;
        if (solicitanteId.HasValue)
        {
            consulta = consulta.Where(ticket => ticket.SolicitanteId == solicitanteId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string búsqueda = query.Search.Trim();
            consulta = consulta.Where(ticket => ticket.Titulo.Contains(búsqueda));
        }

        IOrderedQueryable<Ticket> ordenados = consulta
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .ThenBy(ticket => ticket.UrlId);
        int totalCount = await ordenados.CountAsync(cancellationToken);
        List<TicketListItemData> items = await ordenados
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ticket => new TicketListItemData(
                ticket.UrlId,
                ticket.Titulo,
                context.Users.Where(usuario => usuario.Id == ticket.SolicitanteId)
                    .Select(usuario => usuario.UserName ?? string.Empty)
                    .SingleOrDefault()!,
                ticket.FechaCreacion,
                context.Prioridades.Where(prioridad => prioridad.Id == ticket.PrioridadId)
                    .Select(prioridad => prioridad.Nombre)
                    .SingleOrDefault(),
                ticket.SolicitanteId))
            .ToListAsync(cancellationToken);
        return new PagedResult<TicketListItemData>(items, query.PageNumber, pageSize, totalCount);
    }

    public Task<Ticket?> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.SingleOrDefaultAsync(
            ticket => ticket.UrlId == urlId,
            cancellationToken);
    }

    public Task<TicketDetailsData?> GetDetailsByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets
            .Where(ticket => ticket.UrlId == urlId)
            .Select(ticket => new TicketDetailsData(
                ticket.UrlId,
                ticket.Titulo,
                ticket.Descripcion,
                ticket.Estado.ToString(),
                context.Users.Where(usuario => usuario.Id == ticket.SolicitanteId)
                    .Select(usuario => usuario.UserName ?? string.Empty)
                    .SingleOrDefault()!,
                ticket.FechaCreacion,
                context.Categorías.Where(categoría => categoría.Id == ticket.CategoriaId)
                    .Select(categoría => categoría.Nombre)
                    .SingleOrDefault(),
                context.Categorías.Where(categoría => categoría.Id == ticket.CategoriaId)
                    .Select(categoría => (System.Ulid?)categoría.UrlId)
                    .SingleOrDefault(),
                context.Prioridades.Where(prioridad => prioridad.Id == ticket.PrioridadId)
                    .Select(prioridad => prioridad.Nombre)
                    .SingleOrDefault(),
                context.Prioridades.Where(prioridad => prioridad.Id == ticket.PrioridadId)
                    .Select(prioridad => (System.Ulid?)prioridad.UrlId)
                    .SingleOrDefault(),
                context.Users.Where(usuario => usuario.Id == ticket.AgenteAsignadoId)
                    .Select(usuario => usuario.UserName)
                    .SingleOrDefault(),
                context.Users.Where(usuario => usuario.Id == ticket.AgenteAsignadoId)
                    .Select(usuario => (System.Ulid?)usuario.UrlId)
                    .SingleOrDefault()))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await context.Tickets.AddAsync(ticket, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        context.Tickets.Update(ticket);
        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await context.Tickets
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(item => item.UrlId == urlId, cancellationToken);

        if (ticket is null || ticket.EstaEliminado)
        {
            return;
        }

        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync(cancellationToken);
    }
}
