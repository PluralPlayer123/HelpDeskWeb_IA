namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record TicketsQuery(int PageNumber = 1, string? Search = null);
