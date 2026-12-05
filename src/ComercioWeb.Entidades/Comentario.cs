using ComercioWeb.Entidades.Common;

namespace ComercioWeb.Entidades;

public sealed class Comentario : EntidadAuditable
{
    public int TicketId { get; set; }

    public int UsuarioId { get; set; }

    public string Contenido { get; set; } = string.Empty;
}