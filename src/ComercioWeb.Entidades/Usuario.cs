using Microsoft.AspNetCore.Identity;

namespace ComercioWeb.Entidades;

public sealed class Usuario : IdentityUser<int>
{
    public System.Ulid UrlId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int? CreadoPorId { get; set; }

    public DateTime FechaModificacion { get; set; }

    public int? ModificadoPorId { get; set; }

    public bool EstaEliminado { get; set; }

    public DateTime? FechaEliminacion { get; set; }

    public bool DebeCambiarContraseña { get; set; }
}
