namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record ComentarioData(
    System.Ulid UrlId,
    string Contenido,
    string NombreUsuario);
