namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record TicketListItemData(
    System.Ulid UrlId,
    string Titulo,
    string NombreSolicitante,
    DateTime FechaCreacion,
    string? NombrePrioridad,
    int SolicitanteId);
