namespace ComercioWeb.Web.ViewModels.Permisos;

public sealed class UsuarioPermisosViewModel
{
    public System.Ulid UrlId { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public IReadOnlyCollection<PermisoUsuarioViewModel> Permisos { get; set; } = [];
}
