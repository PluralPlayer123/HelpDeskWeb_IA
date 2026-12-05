using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface IComentarioService
{
    Task<Result<PagedResult<ComentarioData>>> GetPageAsync(
        System.Ulid ticketUrlId,
        ComentarioQuery query,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default);

    Task<Result> CreateAsync(
        ComentarioCreationParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        System.Ulid ticketUrlId,
        System.Ulid comentarioUrlId,
        bool esAdministrador,
        CancellationToken cancellationToken = default);
}
