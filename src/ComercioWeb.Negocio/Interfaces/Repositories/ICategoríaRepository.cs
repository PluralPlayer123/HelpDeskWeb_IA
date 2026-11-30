using ComercioWeb.Entidades;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface ICategoríaRepository
{
    Task<Categoría?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
