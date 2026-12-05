namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record PrioridadParameters(string? Nombre, string? Descripción, int Orden);

public sealed record PrioridadesQuery(int PageNumber = 1, bool? EstaActiva = null);
