using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Tickets;

public sealed class CrearComentarioViewModel
{
    [Display(Name = "Comentario")]
    [Required(ErrorMessage = "El comentario es obligatorio.")]
    [StringLength(500, ErrorMessage = "El comentario no puede superar 500 caracteres.")]
    public string? Contenido { get; set; }
}
