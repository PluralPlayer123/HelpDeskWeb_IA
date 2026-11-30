using ComercioWeb.Entidades;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IPrioridadRepository
{
    Task<Prioridad?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Prioridad?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
