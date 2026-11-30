using ComercioWeb.Entidades;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);
}
