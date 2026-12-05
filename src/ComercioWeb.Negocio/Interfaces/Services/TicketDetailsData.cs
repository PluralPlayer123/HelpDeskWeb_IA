namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record TicketDetailsData(
    System.Ulid UrlId,
    string Titulo,
    string? Descripcion,
    string Estado,
    string NombreSolicitante,
    DateTime FechaCreacion,
    string? NombreCategoria,
    System.Ulid? CategoriaUrlId,
    string? NombrePrioridad,
    System.Ulid? PrioridadUrlId,
    string? NombreAgenteAsignado,
    System.Ulid? AgenteAsignadoUrlId);
