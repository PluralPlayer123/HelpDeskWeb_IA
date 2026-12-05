using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface ICategoríaRepository
{
    Task<Categoría?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Categoría?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<PagedResult<CategoríaData>> GetPageAsync(
        CategoríasQuery query,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CategoríaData>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsActiveNameAsync(
        string normalizedName,
        System.Ulid? excludedUrlId = null,
        CancellationToken cancellationToken = default);

    Task<System.Ulid> AddAsync(Categoría categoría, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Categoría categoría, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);
}
