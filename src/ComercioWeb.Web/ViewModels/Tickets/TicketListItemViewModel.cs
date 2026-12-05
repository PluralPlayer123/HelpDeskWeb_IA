namespace ComercioWeb.Web.ViewModels.Tickets;

public sealed class TicketListItemViewModel
{
    public System.Ulid UrlId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string NombreSolicitante { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public string? NombrePrioridad { get; set; }
}
