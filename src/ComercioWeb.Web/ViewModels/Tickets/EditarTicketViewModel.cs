using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComercioWeb.Web.ViewModels.Tickets;

public sealed class EditarTicketViewModel
{
    public System.Ulid UrlId { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150, ErrorMessage = "El título no puede superar 150 caracteres.")]
    public string? Titulo { get; set; }

    [Display(Name = "Descripción")]
    [StringLength(4000, ErrorMessage = "La descripción no puede superar 4000 caracteres.")]
    public string? Descripcion { get; set; }

    [Display(Name = "Categoría")]
    public System.Ulid? CategoriaUrlId { get; set; }

    [Display(Name = "Prioridad")]
    public System.Ulid? PrioridadUrlId { get; set; }

    [Display(Name = "Destinatario")]
    public System.Ulid? AgenteAsignadoUrlId { get; set; }

    public IReadOnlyCollection<SelectListItem> Categorias { get; set; } = [];

    public IReadOnlyCollection<SelectListItem> Prioridades { get; set; } = [];

    public IReadOnlyCollection<SelectListItem> Destinatarios { get; set; } = [];
}
