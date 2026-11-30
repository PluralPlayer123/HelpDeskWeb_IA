using ComercioWeb.Entidades.Common;

namespace ComercioWeb.Entidades;

public sealed class Categoría : EntidadAuditable
{
    public string Nombre { get; set; } = string.Empty;

    public string? Descripción { get; set; }

    public bool EstaActiva { get; set; } = true;

    public int Orden { get; set; }
}