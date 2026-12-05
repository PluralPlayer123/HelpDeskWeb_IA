namespace ComercioWeb.Web.ViewModels.Permisos;

public sealed class RolPermisosViewModel
{
    public string Nombre { get; set; } = string.Empty;

    public IReadOnlyCollection<PermisoViewModel> Permisos { get; set; } = [];
}
