using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface ITicketService
{
    Task<Result<TicketCreationResult>> CreateTicketAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken = default);

    Task<Result<PagedResult<TicketListItemData>>> GetPageAsync(
        TicketsQuery query,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default);

    Task<Result<TicketDetailsData>> GetDetailsAsync(
        System.Ulid urlId,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        System.Ulid urlId,
        TicketUpdateParameters parametros,
        bool esAdministrador,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        System.Ulid urlId,
        bool esAdministrador,
        CancellationToken cancellationToken = default);
}

public sealed record TicketCreationParameters(
    string? Titulo,
    string? Descripcion,
    System.Ulid? PrioridadUrlId,
    System.Ulid? CategoriaUrlId,
    int SolicitanteId,
    System.Ulid? AgenteAsignadoUrlId);

public sealed record TicketCreationResult(System.Ulid UrlId, int Id);
