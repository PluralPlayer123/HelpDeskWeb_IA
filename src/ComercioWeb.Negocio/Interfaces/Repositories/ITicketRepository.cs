using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<PagedResult<TicketListItemData>> GetPageAsync(
        TicketsQuery query,
        int? solicitanteId,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Ticket?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<TicketDetailsData?> GetDetailsByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default);

    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);
}
