using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Cuenta;

public sealed class CambiarContraseñaViewModel
{
    [Required(ErrorMessage = "El password actual es obligatorio.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password actual")]
    public string PasswordActual { get; set; } = string.Empty;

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
