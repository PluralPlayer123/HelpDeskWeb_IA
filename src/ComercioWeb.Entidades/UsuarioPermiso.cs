namespace ComercioWeb.Entidades;

public sealed class UsuarioPermiso
{
    public int UsuarioId { get; set; }

    public int PermisoId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Permiso Permiso { get; set; } = null!;
}
