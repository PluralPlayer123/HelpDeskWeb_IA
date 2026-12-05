using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class TicketService(
    ITicketRepository ticketRepository,
    ICategoríaRepository categoríaRepository,
    IPrioridadRepository prioridadRepository,
    IUsuarioRepository usuarioRepository) : ITicketService
{
    private const int PageSize = 10;

    public async Task<Result<TicketCreationResult>> CreateTicketAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validacion = ValidateInput(parametros);
        if (validacion is not null)
        {
            return Result<TicketCreationResult>.Fallo(validacion.Error!, validacion.Mensaje);
        }

        Result<(Categoría? Categoría, TicketRecipientData? Destinatario)> relaciones =
            await ValidateRelationsAsync(parametros, cancellationToken);
        if (!relaciones.EsExito)
        {
            return Result<TicketCreationResult>.Fallo(relaciones.Error!, relaciones.Mensaje);
        }

        Prioridad? prioridad = await GetPriorityAsync(parametros.PrioridadUrlId, cancellationToken);
        if (prioridad is null)
        {
            return Result<TicketCreationResult>.Fallo(
                CodigosError.PrioridadNoEncontrada,
                "La prioridad indicada no existe o no está activa.");
        }

        return await SaveTicketAsync(parametros, prioridad, relaciones.Valor, cancellationToken);
    }

    private async Task<Result<TicketCreationResult>> SaveTicketAsync(
        TicketCreationParameters parametros,
        Prioridad prioridad,
        (Categoría? Categoría, TicketRecipientData? Destinatario) relaciones,
        CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = parametros.Titulo!.Trim(),
            Descripcion = NormalizeDescription(parametros.Descripcion),
            PrioridadId = prioridad.Id,
            CategoriaId = relaciones.Categoría?.Id,
            SolicitanteId = parametros.SolicitanteId,
            AgenteAsignadoId = relaciones.Destinatario?.UsuarioId
        };
        await ticketRepository.AddAsync(ticket, cancellationToken);
        return Result<TicketCreationResult>.Exito(new TicketCreationResult(ticket.UrlId, ticket.Id));
    }

    public async Task<Result<PagedResult<TicketListItemData>>> GetPageAsync(
        TicketsQuery query,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
        {
            return Result<PagedResult<TicketListItemData>>.Fallo(
                CodigosError.PaginaInvalida,
                "El número de página debe ser mayor que cero.");
        }

        if (usuarioId <= 0)
        {
            return Result<PagedResult<TicketListItemData>>.Fallo(
                CodigosError.TicketAccesoNoAutorizado,
                "No se pudo identificar al usuario actual.");
        }

        PagedResult<TicketListItemData> página = await ticketRepository.GetPageAsync(
            query,
            esAdministrador ? null : usuarioId,
            PageSize,
            cancellationToken);
        return Result<PagedResult<TicketListItemData>>.Exito(página);
    }

    public async Task<Result<TicketDetailsData>> GetDetailsAsync(
        System.Ulid urlId,
        int usuarioId,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0)
        {
            return TicketAccessDeniedDetails();
        }

        Ticket? ticket = await ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null)
        {
            return TicketNotFoundDetails();
        }

        if (!esAdministrador && ticket.SolicitanteId != usuarioId)
        {
            return TicketAccessDeniedDetails();
        }

        TicketDetailsData? details = await ticketRepository.GetDetailsByUrlIdAsync(urlId, cancellationToken);
        return details is null
            ? TicketNotFoundDetails()
            : Result<TicketDetailsData>.Exito(details);
    }

    public async Task<Result> UpdateAsync(
        System.Ulid urlId,
        TicketUpdateParameters parametros,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (!esAdministrador)
        {
            return TicketAccessDenied();
        }

        Result? validation = ValidateUpdateInput(parametros);
        if (validation is not null)
        {
            return validation;
        }

        Ticket? ticket = await ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null)
        {
            return TicketNotFound();
        }

        Result<(Categoría? Categoría, Prioridad Prioridad, TicketRecipientData? Destinatario)> relations =
            await ValidateUpdateRelationsAsync(parametros, cancellationToken);
        if (!relations.EsExito)
        {
            return Result.Fallo(relations.Error!, relations.Mensaje);
        }

        ticket.Titulo = parametros.Titulo!.Trim();
        ticket.Descripcion = NormalizeDescription(parametros.Descripcion);
        (Categoría? categoría, Prioridad prioridad, TicketRecipientData? destinatario) = relations.Valor!;
        ticket.CategoriaId = categoría?.Id;
        ticket.PrioridadId = prioridad.Id;
        ticket.AgenteAsignadoId = destinatario?.UsuarioId;
        bool actualizado = await ticketRepository.UpdateAsync(ticket, cancellationToken);
        return actualizado
            ? Result.Exito("El ticket se actualizó correctamente.")
            : TicketNotFound();
    }

    public async Task<Result> DeleteAsync(
        System.Ulid urlId,
        bool esAdministrador,
        CancellationToken cancellationToken = default)
    {
        if (!esAdministrador)
        {
            return TicketAccessDenied();
        }

        Ticket? ticket = await ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null)
        {
            return TicketNotFound();
        }

        await ticketRepository.DeleteAsync(urlId, cancellationToken);
        return Result.Exito("El ticket se eliminó correctamente.");
    }

    private async Task<Result<(Categoría? Categoría, Prioridad Prioridad, TicketRecipientData? Destinatario)>>
        ValidateUpdateRelationsAsync(
        TicketUpdateParameters parametros,
        CancellationToken cancellationToken)
    {
        Categoría? categoría = null;
        if (parametros.CategoriaUrlId is not null)
        {
            categoría = await categoríaRepository.GetByUrlIdAsync(
                parametros.CategoriaUrlId.Value,
                cancellationToken);
            Result? validacionCategoria = ValidateCategory(categoría);
            if (validacionCategoria is not null)
            {
                return Result<(Categoría?, Prioridad, TicketRecipientData?)>.Fallo(
                    validacionCategoria.Error!, validacionCategoria.Mensaje);
            }
        }

        Prioridad? prioridad = await GetPriorityAsync(parametros.PrioridadUrlId, cancellationToken);
        if (prioridad is null)
        {
            return Result<(Categoría?, Prioridad, TicketRecipientData?)>.Fallo(
                parametros.PrioridadUrlId is null ? CodigosError.PrioridadNoEncontrada : CodigosError.PrioridadInactiva,
                "La prioridad indicada no existe o no está activa.");
        }

        TicketRecipientData? destinatario = await GetRecipientAsync(parametros.AgenteAsignadoUrlId, cancellationToken);
        if (parametros.AgenteAsignadoUrlId is not null && destinatario is null)
        {
            return Result<(Categoría?, Prioridad, TicketRecipientData?)>.Fallo(
                CodigosError.AgenteNoEncontrado, "El destinatario indicado no existe o no tiene un rol permitido.");
        }

        return Result<(Categoría?, Prioridad, TicketRecipientData?)>.Exito((categoría, prioridad, destinatario));
    }

    private static Result? ValidateUpdateInput(TicketUpdateParameters parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Titulo))
        {
            return Result.Fallo(CodigosError.TituloObligatorio, "El título del ticket es obligatorio.");
        }

        if (parametros.Titulo.Trim().Length > 150)
        {
            return Result.Fallo(CodigosError.TituloLongitudInvalida, "El título no puede superar 150 caracteres.");
        }

        return parametros.Descripcion?.Length > 4000
            ? Result.Fallo(CodigosError.DescripcionLongitudInvalida, "La descripción no puede superar 4000 caracteres.")
            : null;
    }

    private static Result<TicketDetailsData> TicketNotFoundDetails()
    {
        return Result<TicketDetailsData>.Fallo(
            CodigosError.TicketNoEncontrado,
            "El ticket solicitado no existe.");
    }

    private static Result TicketNotFound()
    {
        return Result.Fallo(CodigosError.TicketNoEncontrado, "El ticket solicitado no existe.");
    }

    private static Result<TicketDetailsData> TicketAccessDeniedDetails()
    {
        return Result<TicketDetailsData>.Fallo(
            CodigosError.TicketAccesoNoAutorizado,
            "No tiene permiso para consultar este ticket.");
    }

    private static Result TicketAccessDenied()
    {
        return Result.Fallo(CodigosError.TicketAccesoNoAutorizado, "No tiene permiso para modificar este ticket.");
    }

    private static Result? ValidateInput(TicketCreationParameters parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Titulo))
        {
            return Result.Fallo(CodigosError.TituloObligatorio, "El título del ticket es obligatorio.");
        }

        if (parametros.Titulo.Trim().Length > 150)
        {
            return Result.Fallo(CodigosError.TituloLongitudInvalida, "El título no puede superar 150 caracteres.");
        }

        if (parametros.Descripcion?.Length > 4000)
        {
            return Result.Fallo(CodigosError.DescripcionLongitudInvalida, "La descripción no puede superar 4000 caracteres.");
        }

        if (parametros.SolicitanteId <= 0)
        {
            return Result.Fallo(CodigosError.SolicitanteObligatorio, "El solicitante del ticket es obligatorio.");
        }

        return null;
    }

    private async Task<Result<(Categoría? Categoría, TicketRecipientData? Destinatario)>> ValidateRelationsAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken)
    {
        Categoría? categoría = null;
        if (parametros.CategoriaUrlId is not null)
        {
            categoría = await categoríaRepository.GetByUrlIdAsync(
                parametros.CategoriaUrlId.Value,
                cancellationToken);
            Result? validacionCategoria = ValidateCategory(categoría);
            if (validacionCategoria is not null)
            {
                return Result<(Categoría?, TicketRecipientData?)>.Fallo(
                    validacionCategoria.Error!, validacionCategoria.Mensaje);
            }
        }

        Usuario? solicitante = await usuarioRepository.GetByIdAsync(parametros.SolicitanteId, cancellationToken);
        if (solicitante is null || solicitante.EstaEliminado)
        {
            return Result<(Categoría?, TicketRecipientData?)>.Fallo(
                CodigosError.SolicitanteNoEncontrado, "El solicitante indicado no existe.");
        }

        TicketRecipientData? destinatario = await GetRecipientAsync(parametros.AgenteAsignadoUrlId, cancellationToken);
        if (parametros.AgenteAsignadoUrlId is not null && destinatario is null)
        {
            return Result<(Categoría?, TicketRecipientData?)>.Fallo(
                CodigosError.AgenteNoEncontrado, "El destinatario indicado no existe o no tiene un rol permitido.");
        }

        return Result<(Categoría?, TicketRecipientData?)>.Exito((categoría, destinatario));
    }

    private static Result? ValidateCategory(Categoría? categoría)
    {
        if (categoría is null)
        {
            return Result.Fallo(CodigosError.CategoriaNoEncontrada, "La categoría indicada no existe.");
        }

        return !categoría.EstaActiva || categoría.EstaEliminado
            ? Result.Fallo(CodigosError.CategoriaInactiva, "La categoría indicada no está activa.")
            : null;
    }

    private async Task<TicketRecipientData?> GetRecipientAsync(
        System.Ulid? agenteUrlId,
        CancellationToken cancellationToken)
    {
        if (agenteUrlId is null)
        {
            return null;
        }

        return await usuarioRepository.GetTicketRecipientByUrlIdAsync(
            agenteUrlId.Value,
            cancellationToken);
    }

    private async Task<Prioridad?> GetPriorityAsync(System.Ulid? prioridadUrlId, CancellationToken cancellationToken)
    {
        Prioridad? prioridad = prioridadUrlId is null
            ? await prioridadRepository.GetByNombreAsync("Media", cancellationToken)
            : await prioridadRepository.GetByUrlIdAsync(prioridadUrlId.Value, cancellationToken);

        return prioridad is not null && prioridad.EstaActiva && !prioridad.EstaEliminado
            ? prioridad
            : null;
    }

    private static string? NormalizeDescription(string? descripcion)
    {
        return string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
    }
}