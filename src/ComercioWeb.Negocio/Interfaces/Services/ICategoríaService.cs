using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface ICategoríaService
{
    Task<Result<PagedResult<CategoríaData>>> GetPageAsync(
        CategoríasQuery query,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyCollection<CategoríaData>>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<Result<CategoríaData>> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default);

    Task<Result<CategoríaData>> CreateAsync(
        CategoríaParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result<CategoríaData>> UpdateAsync(
        System.Ulid urlId,
        CategoríaParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result> ActivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> ValidateActiveAsync(int id, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
