namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record CategoríaParameters(string? Nombre, string? Descripción, int Orden);

public sealed record CategoríasQuery(int PageNumber = 1, string? Search = null, bool? EstaActiva = null);
