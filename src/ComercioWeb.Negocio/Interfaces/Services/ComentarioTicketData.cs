using ComercioWeb.Entidades.Enums;

namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record ComentarioTicketData(
    int TicketId,
    int SolicitanteId,
    EstadoTicket Estado);
