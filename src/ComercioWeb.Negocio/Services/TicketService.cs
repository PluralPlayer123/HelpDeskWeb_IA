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
    public async Task<Result<TicketCreationResult>> CreateTicketAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validacion = ValidateInput(parametros);
        if (validacion is not null)
        {
            return Result<TicketCreationResult>.Fallo(validacion.Error!, validacion.Mensaje);
        }

        Result? relaciones = await ValidateRelationsAsync(parametros, cancellationToken);
        if (relaciones is not null)
        {
            return Result<TicketCreationResult>.Fallo(relaciones.Error!, relaciones.Mensaje);
        }

        Prioridad? prioridad = await GetPriorityAsync(parametros.PrioridadId, cancellationToken);
        if (prioridad is null)
        {
            return Result<TicketCreationResult>.Fallo(
                CodigosError.PrioridadNoEncontrada,
                "La prioridad indicada no existe o no está activa.");
        }

        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = parametros.Titulo!.Trim(),
            Descripcion = NormalizeDescription(parametros.Descripcion),
            PrioridadId = prioridad.Id,
            CategoriaId = parametros.CategoriaId,
            SolicitanteId = parametros.SolicitanteId,
            AgenteAsignadoId = parametros.AgenteAsignadoId
        };

        await ticketRepository.AddAsync(ticket, cancellationToken);
        return Result<TicketCreationResult>.Exito(new TicketCreationResult(ticket.UrlId, ticket.Id));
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

        if (parametros.CategoriaId <= 0)
        {
            return Result.Fallo(CodigosError.CategoriaObligatoria, "La categoría del ticket es obligatoria.");
        }

        if (parametros.SolicitanteId <= 0)
        {
            return Result.Fallo(CodigosError.SolicitanteObligatorio, "El solicitante del ticket es obligatorio.");
        }

        return null;
    }

    private async Task<Result?> ValidateRelationsAsync(
        TicketCreationParameters parametros,
        CancellationToken cancellationToken)
    {
        Categoría? categoría = await categoríaRepository.GetByIdAsync(parametros.CategoriaId, cancellationToken);
        if (categoría is null)
        {
            return Result.Fallo(CodigosError.CategoriaNoEncontrada, "La categoría indicada no existe.");
        }

        if (!categoría.EstaActiva || categoría.EstaEliminado)
        {
            return Result.Fallo(CodigosError.CategoriaInactiva, "La categoría indicada no está activa.");
        }

        Usuario? solicitante = await usuarioRepository.GetByIdAsync(parametros.SolicitanteId, cancellationToken);
        if (solicitante is null || solicitante.EstaEliminado)
        {
            return Result.Fallo(CodigosError.SolicitanteNoEncontrado, "El solicitante indicado no existe.");
        }

        return await ValidateAgentAsync(parametros.AgenteAsignadoId, cancellationToken);
    }

    private async Task<Result?> ValidateAgentAsync(int? agenteId, CancellationToken cancellationToken)
    {
        if (agenteId is null)
        {
            return null;
        }

        Usuario? agente = await usuarioRepository.GetByIdAsync(agenteId.Value, cancellationToken);
        return agente is null || agente.EstaEliminado
            ? Result.Fallo(CodigosError.AgenteNoEncontrado, "El agente indicado no existe.")
            : null;
    }

    private async Task<Prioridad?> GetPriorityAsync(int? prioridadId, CancellationToken cancellationToken)
    {
        Prioridad? prioridad = prioridadId is null
            ? await prioridadRepository.GetByNombreAsync("Media", cancellationToken)
            : await prioridadRepository.GetByIdAsync(prioridadId.Value, cancellationToken);

        return prioridad is not null && prioridad.EstaActiva && !prioridad.EstaEliminado
            ? prioridad
            : null;
    }

    private static string? NormalizeDescription(string? descripcion)
    {
        return string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
    }
}