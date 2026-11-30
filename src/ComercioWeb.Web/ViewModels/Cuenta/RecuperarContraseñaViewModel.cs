using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Cuenta;

public sealed class RecuperarContraseñaViewModel
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Introduce un email válido.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    public string? Token { get; set; }

    [Required(ErrorMessage = "El nuevo password es obligatorio.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nuevo password")]
    public string NuevoPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debes verificar el nuevo password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NuevoPassword), ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Verificar nuevo password")]
    public string VerificarNuevoPassword { get; set; } = string.Empty;
}
