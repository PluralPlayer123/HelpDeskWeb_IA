using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Enums;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class ComentarioService(IComentarioRepository comentarioRepository) : IComentarioService
{
    private const int PageSize = 10;
    private const int MaxContenidoLength = 500;

    public async Task<Result<PagedResult<ComentarioData>>> GetPageAsync(
        System.Ulid ticketUrlId,
        ComentarioQuery query,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
        {
            return Result<PagedResult<ComentarioData>>.Fallo(
                CodigosError.PaginaInvalida,
                "El número de página debe ser mayor que cero.");
        }

        Result<ComentarioTicketData> ticketResult = await GetAuthorizedTicketAsync(
            ticketUrlId, usuarioId, esAdministrador, cancellationToken);
        if (!ticketResult.EsExito)
        {
            return Result<PagedResult<ComentarioData>>.Fallo(ticketResult.Error!, ticketResult.Mensaje);
        }

        PagedResult<ComentarioData> página = await comentarioRepository.GetPageAsync(
            ticketUrlId, query, PageSize, cancellationToken);
        return Result<PagedResult<ComentarioData>>.Exito(página);
    }

    public async Task<Result> CreateAsync(
        ComentarioCreationParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validation = ValidateContent(parametros.Contenido);
        if (validation is not null)
        {
            return validation;
        }

        Result<ComentarioTicketData> ticketResult = await GetAuthorizedTicketAsync(
            parametros.TicketUrlId, parametros.UsuarioId, parametros.EsAdministrador, cancellationToken);
        if (!ticketResult.EsExito)
        {
            return Result.Fallo(ticketResult.Error!, ticketResult.Mensaje);
        }

        ComentarioTicketData ticket = ticketResult.Valor!;
        if (ticket.Estado is not (EstadoTicket.Abierto or EstadoTicket.EnProgreso))
        {
            return Result.Fallo(CodigosError.TicketEstadoNoPermitido, "No se pueden agregar comentarios a este ticket.");
        }

        var comentario = new Comentario
        {
            UrlId = System.Ulid.NewUlid(),
            TicketId = ticket.TicketId,
            UsuarioId = parametros.UsuarioId,
            Contenido = parametros.Contenido!.Trim()
        };
        await comentarioRepository.AddAsync(comentario, cancellationToken);
        return Result.Exito("El comentario se agregó correctamente.");
    }

    public async Task<Result> DeleteAsync(
        System.Ulid ticketUrlId,
        System.Ulid comentarioUrlId,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (!esAdministrador)
        {
            return TicketAccessDenied();
        }

        ComentarioTicketData? ticket = await comentarioRepository.GetTicketDataAsync(ticketUrlId, cancellationToken);
        if (ticket is null)
        {
            return TicketNotFound();
        }

        bool eliminado = await comentarioRepository.DeleteAsync(ticketUrlId, comentarioUrlId, cancellationToken);
        return eliminado
            ? Result.Exito("El comentario se eliminó correctamente.")
            : Result.Fallo(CodigosError.ComentarioNoEncontrado, "El comentario solicitado no existe en este ticket.");
    }

    private async Task<Result<ComentarioTicketData>> GetAuthorizedTicketAsync(
        System.Ulid ticketUrlId,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken)
    {
        if (usuarioId <= 0)
        {
            return TicketAccessDeniedData();
        }

        ComentarioTicketData? ticket = await comentarioRepository.GetTicketDataAsync(ticketUrlId, cancellationToken);
        if (ticket is null)
        {
            return TicketNotFoundData();
        }

        return esAdministrador || ticket.SolicitanteId == usuarioId
            ? Result<ComentarioTicketData>.Exito(ticket)
            : TicketAccessDeniedData();
    }

    private static Result? ValidateContent(string? contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido))
        {
            return Result.Fallo(
                CodigosError.ComentarioContenidoObligatorio,
                "El contenido del comentario es obligatorio.");
        }

        return contenido.Trim().Length > MaxContenidoLength
            ? Result.Fallo(
                CodigosError.ComentarioContenidoLongitudInvalida,
                "El comentario no puede superar 500 caracteres.")
            : null;
    }

    private static Result TicketAccessDenied()
    {
        return Result.Fallo(CodigosError.TicketAccesoNoAutorizado, "No tiene permiso para realizar esta operación.");
    }

    private static Result<ComentarioTicketData> TicketAccessDeniedData()
    {
        return Result<ComentarioTicketData>.Fallo(
            CodigosError.TicketAccesoNoAutorizado,
            "No tiene permiso para consultar este ticket.");
    }

    private static Result TicketNotFound()
    {
        return Result.Fallo(CodigosError.TicketNoEncontrado, "El ticket solicitado no existe.");
    }

    private static Result<ComentarioTicketData> TicketNotFoundData()
    {
        return Result<ComentarioTicketData>.Fallo(CodigosError.TicketNoEncontrado, "El ticket solicitado no existe.");
    }
}
