using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class TicketRepository(ComercioWebDbContext context) : ITicketRepository
{
    public Task<Ticket?> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.SingleOrDefaultAsync(
            ticket => ticket.UrlId == urlId,
            cancellationToken);
    }

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await context.Tickets.AddAsync(ticket, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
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
