using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Usuarios;

public sealed class CreateUsuarioViewModel
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Introduce un email válido.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona un rol.")]
    [RegularExpression("^(Solicitante|Agente)$", ErrorMessage = "Solo puedes crear solicitantes o agentes.")]
    [Display(Name = "Rol")]
    public string Role { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña temporal es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña temporal")]
    public string TemporaryPassword { get; set; } = string.Empty;
}
