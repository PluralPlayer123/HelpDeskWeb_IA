using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IComentarioRepository
{
    Task<ComentarioTicketData?> GetTicketDataAsync(
        System.Ulid ticketUrlId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ComentarioData>> GetPageAsync(
        System.Ulid ticketUrlId,
        ComentarioQuery query,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(Comentario comentario, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        System.Ulid ticketUrlId,
        System.Ulid comentarioUrlId,
        CancellationToken cancellationToken = default);
}
