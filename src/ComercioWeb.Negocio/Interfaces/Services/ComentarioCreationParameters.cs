namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record ComentarioCreationParameters(
    System.Ulid TicketUrlId,
    string? Contenido,
    int UsuarioId,
    bool EsAdministrador);
