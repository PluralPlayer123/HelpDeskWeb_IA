namespace ComercioWeb.Web.ViewModels.Permisos;

public sealed class PermisoUsuarioViewModel
{
    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Modulo { get; set; } = string.Empty;

    public bool EsDirecto { get; set; }

    public IReadOnlyCollection<string> Roles { get; set; } = [];
}
