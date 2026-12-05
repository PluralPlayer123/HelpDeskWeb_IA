namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record TicketUpdateParameters(
    string? Titulo,
    string? Descripcion,
    System.Ulid? PrioridadUrlId,
    System.Ulid? CategoriaUrlId,
    System.Ulid? AgenteAsignadoUrlId);
