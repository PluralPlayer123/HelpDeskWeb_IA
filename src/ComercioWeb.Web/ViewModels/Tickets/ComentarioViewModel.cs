namespace ComercioWeb.Web.ViewModels.Tickets;

public sealed class ComentarioViewModel
{
    public System.Ulid UrlId { get; set; }

    public string Contenido { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;
}
