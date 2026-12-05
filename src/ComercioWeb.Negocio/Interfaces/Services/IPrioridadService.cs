using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IPrioridadService
{
    Task<Result<PagedResult<PrioridadData>>> GetPageAsync(
        PrioridadesQuery query,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyCollection<PrioridadData>>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<Result<PrioridadData>> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default);

    Task<Result<PrioridadData>> CreateAsync(
        PrioridadParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result<PrioridadData>> UpdateAsync(
        System.Ulid urlId,
        PrioridadParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result> ActivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default);

    Task<Result> ValidateActiveAsync(int id, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
