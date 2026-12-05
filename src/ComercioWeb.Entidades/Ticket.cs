using ComercioWeb.Entidades.Common;
using ComercioWeb.Entidades.Enums;

namespace ComercioWeb.Entidades;

public sealed class Ticket : EntidadAuditable
{
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public EstadoTicket Estado { get; private set; } = EstadoTicket.Abierto;

    public int? PrioridadId { get; set; }

    public int? CategoriaId { get; set; }

    public int SolicitanteId { get; set; }

    public int? AgenteAsignadoId { get; set; }
}