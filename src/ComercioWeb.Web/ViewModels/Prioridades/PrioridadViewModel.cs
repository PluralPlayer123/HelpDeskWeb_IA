using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Prioridades;

public sealed class PrioridadViewModel
{
    public System.Ulid UrlId { get; set; }

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string? Nombre { get; set; }

    [Display(Name = "Descripción")]
    [StringLength(4000, ErrorMessage = "La descripción no puede superar 4000 caracteres.")]
    public string? Descripción { get; set; }

    [Display(Name = "Orden")]
    [Range(0, int.MaxValue, ErrorMessage = "El orden debe ser cero o mayor.")]
    public int Orden { get; set; }

    public bool EstaActiva { get; set; } = true;

    public bool EstaProtegida { get; set; }
}
