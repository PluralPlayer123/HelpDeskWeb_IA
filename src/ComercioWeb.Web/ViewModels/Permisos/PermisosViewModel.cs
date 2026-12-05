namespace ComercioWeb.Web.ViewModels.Permisos;

public sealed class PermisosViewModel
{
    public IReadOnlyCollection<PermisoViewModel> Permisos { get; set; } = [];

    public IReadOnlyCollection<RolPermisosViewModel> Roles { get; set; } = [];

    public UsuarioPermisosViewModel? Usuario { get; set; }

    public System.Ulid? UsuarioUrlId { get; set; }

    public string? Error { get; set; }
}
