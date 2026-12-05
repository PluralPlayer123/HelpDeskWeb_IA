namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record PrioridadData(System.Ulid UrlId, string Nombre, string? Descripción, bool EstaActiva, int Orden);
