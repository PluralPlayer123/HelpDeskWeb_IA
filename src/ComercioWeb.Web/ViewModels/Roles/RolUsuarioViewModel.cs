using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.ViewModels.Roles;

public sealed class RolUsuarioViewModel
{
    public IReadOnlyCollection<ComercioWeb.Negocio.Interfaces.Services.AdministrationUserData> Usuarios { get; set; } = [];

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public ComercioWeb.Negocio.Interfaces.Services.UserRolesData? UsuarioSeleccionado { get; set; }

    public string? Error { get; set; }

    [Required]
    public System.Ulid UsuarioUrlId { get; set; }

    [Required(ErrorMessage = "Selecciona un rol.")]
    [RegularExpression("^(Solicitante|Agente|Administrador)$", ErrorMessage = "El rol seleccionado no está permitido.")]
    public string Rol { get; set; } = string.Empty;

    public bool Asignar { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El número de página debe ser mayor que cero.")]
    public int PageNumber { get; set; } = 1;

    public string? Search { get; set; }
}
