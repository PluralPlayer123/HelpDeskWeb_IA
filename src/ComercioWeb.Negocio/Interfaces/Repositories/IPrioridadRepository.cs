using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IPrioridadRepository
{
    Task<Prioridad?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Prioridad?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);

    Task<Prioridad?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<PagedResult<PrioridadData>> GetPageAsync(
        PrioridadesQuery query,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<PrioridadData>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsActiveNameAsync(
        string normalizedName,
        System.Ulid? excludedUrlId = null,
        CancellationToken cancellationToken = default);

    Task<System.Ulid> AddAsync(Prioridad prioridad, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Prioridad prioridad, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);
}
