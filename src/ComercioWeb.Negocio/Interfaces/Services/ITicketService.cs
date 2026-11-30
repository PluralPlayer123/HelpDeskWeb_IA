using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface ITicketService
{
    Task<Result<TicketCreationResult>> CreateTicketAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken = default);
}

public sealed record TicketCreationParameters(
    string? Titulo,
    string? Descripcion,
    int? PrioridadId,
    int CategoriaId,
    int SolicitanteId,
    int? AgenteAsignadoId);

public sealed record TicketCreationResult(System.Ulid UrlId, int Id);
