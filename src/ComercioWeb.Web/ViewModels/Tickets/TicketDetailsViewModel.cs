namespace ComercioWeb.Web.ViewModels.Tickets;

public sealed class TicketDetailsViewModel
{
    public System.Ulid UrlId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public string Estado { get; set; } = string.Empty;

    public string NombreSolicitante { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public string? NombreCategoria { get; set; }

    public string? NombrePrioridad { get; set; }

    public string? NombreAgenteAsignado { get; set; }

    public IReadOnlyCollection<ComentarioViewModel> Comentarios { get; set; } = [];

    public CrearComentarioViewModel NuevoComentario { get; set; } = new();

    public int NumeroPaginaComentarios { get; set; } = 1;

    public int TamanoPaginaComentarios { get; set; }

    public int TotalComentarios { get; set; }

    public int TotalPaginasComentarios { get; set; }
}
