using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IPrioridadService
{
    Task<Result> ValidateActiveAsync(int id, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
