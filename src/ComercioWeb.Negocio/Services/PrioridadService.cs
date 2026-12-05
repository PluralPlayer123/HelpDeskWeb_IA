using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class PrioridadService(IPrioridadRepository prioridadRepository) : IPrioridadService
{
    private const int PageSize = 10;
    private const int MaxNameLength = 150;
    private const int MaxDescriptionLength = 4000;
    private const string DefaultPriorityName = "Media";

    public async Task<Result<PagedResult<PrioridadData>>> GetPageAsync(
        PrioridadesQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
        {
            return Result<PagedResult<PrioridadData>>.Fallo(
                CodigosError.PrioridadOrdenInvalido,
                "El número de página debe ser mayor que cero.");
        }

        PagedResult<PrioridadData> página = await prioridadRepository.GetPageAsync(
            query,
            PageSize,
            cancellationToken);
        return Result<PagedResult<PrioridadData>>.Exito(página);
    }

    public async Task<Result<IReadOnlyCollection<PrioridadData>>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<PrioridadData> prioridades = await prioridadRepository.GetActiveAsync(cancellationToken);
        return Result<IReadOnlyCollection<PrioridadData>>.Exito(prioridades);
    }

    public async Task<Result<PrioridadData>> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        Prioridad? prioridad = await prioridadRepository.GetByUrlIdAsync(urlId, cancellationToken);
        return prioridad is null ? PriorityNotFound() : Result<PrioridadData>.Exito(ToData(prioridad));
    }

    public async Task<Result<PrioridadData>> CreateAsync(
        PrioridadParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validation = Validate(parametros);
        if (validation is not null)
        {
            return Result<PrioridadData>.Fallo(validation.Error!, validation.Mensaje);
        }

        string nombre = parametros.Nombre!.Trim();
        if (await prioridadRepository.ExistsActiveNameAsync(
                NormalizeName(nombre),
                cancellationToken: cancellationToken))
        {
            return PriorityNameConflict();
        }

        Prioridad prioridad = CreatePriority(parametros, nombre);
        System.Ulid urlId = await prioridadRepository.AddAsync(prioridad, cancellationToken);
        prioridad.UrlId = urlId;
        return Result<PrioridadData>.Exito(ToData(prioridad));
    }

    public async Task<Result<PrioridadData>> UpdateAsync(
        System.Ulid urlId,
        PrioridadParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validation = Validate(parametros);
        if (validation is not null)
        {
            return Result<PrioridadData>.Fallo(validation.Error!, validation.Mensaje);
        }

        Prioridad? prioridad = await prioridadRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (prioridad is null)
        {
            return PriorityNotFound();
        }

        if (IsDefaultPriority(prioridad))
        {
            return DefaultPriorityProtected<PrioridadData>();
        }

        string nombre = parametros.Nombre!.Trim();
        if (await prioridadRepository.ExistsActiveNameAsync(NormalizeName(nombre), urlId, cancellationToken))
        {
            return PriorityNameConflict();
        }

        ApplyChanges(prioridad, parametros, nombre);
        await prioridadRepository.UpdateAsync(prioridad, cancellationToken);
        return Result<PrioridadData>.Exito(ToData(prioridad));
    }

    public Task<Result> ActivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        return SetActiveAsync(urlId, true, cancellationToken);
    }

    public Task<Result> DeactivateAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        return SetActiveAsync(urlId, false, cancellationToken);
    }

    public async Task<Result> DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        Prioridad? prioridad = await prioridadRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (prioridad is null)
        {
            return Result.Exito();
        }

        if (IsDefaultPriority(prioridad))
        {
            return DefaultPriorityProtected();
        }

        await prioridadRepository.DeleteAsync(urlId, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> ValidateActiveAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var prioridad = await prioridadRepository.GetByIdAsync(id, cancellationToken);
        if (prioridad is null)
        {
            return Result.Fallo(CodigosError.PrioridadNoEncontrada, "La prioridad indicada no existe.");
        }

        return prioridad.EstaActiva && !prioridad.EstaEliminado
            ? Result.Exito()
            : Result.Fallo(CodigosError.PrioridadInactiva, "La prioridad indicada no está activa.");
    }

    public async Task<Result> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var prioridad = await prioridadRepository.GetByIdAsync(id, cancellationToken);
        if (prioridad is null)
        {
            return Result.Fallo(
                CodigosError.PrioridadNoEncontradaParaDesactivar,
                "La prioridad indicada no existe.");
        }

        if (!prioridad.EstaActiva || prioridad.EstaEliminado)
        {
            return Result.Exito();
        }

        if (IsDefaultPriority(prioridad))
        {
            return DefaultPriorityProtected();
        }

        prioridad.EstaActiva = false;
        await prioridadRepository.DeleteAsync(id, cancellationToken);
        return Result.Exito();
    }

    private async Task<Result> SetActiveAsync(
        System.Ulid urlId,
        bool estaActiva,
        CancellationToken cancellationToken)
    {
        Prioridad? prioridad = await prioridadRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (prioridad is null)
        {
            return Result.Fallo(CodigosError.PrioridadAdministracionNoEncontrada, "La prioridad no existe.");
        }

        if (IsDefaultPriority(prioridad))
        {
            return estaActiva && prioridad.EstaActiva
                ? Result.Exito()
                : DefaultPriorityProtected();
        }

        if (prioridad.EstaActiva == estaActiva)
        {
            return Result.Exito();
        }

        if (estaActiva && await prioridadRepository.ExistsActiveNameAsync(
                NormalizeName(prioridad.Nombre),
                urlId,
                cancellationToken))
        {
            return Result.Fallo(CodigosError.PrioridadNombreDuplicado, "Ya existe una prioridad activa con ese nombre.");
        }

        prioridad.EstaActiva = estaActiva;
        await prioridadRepository.UpdateAsync(prioridad, cancellationToken);
        return Result.Exito();
    }

    private static Result? Validate(PrioridadParameters parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Nombre))
        {
            return Result.Fallo(CodigosError.PrioridadNombreObligatorio, "El nombre de la prioridad es obligatorio.");
        }

        if (parametros.Nombre.Trim().Length > MaxNameLength)
        {
            return Result.Fallo(CodigosError.PrioridadNombreLongitudInvalida, "El nombre no puede superar 150 caracteres.");
        }

        if (parametros.Descripción?.Length > MaxDescriptionLength)
        {
            return Result.Fallo(
                CodigosError.PrioridadDescripcionLongitudInvalida,
                "La descripción no puede superar 4000 caracteres.");
        }

        return parametros.Orden < 0
            ? Result.Fallo(CodigosError.PrioridadOrdenInvalido, "El orden no puede ser negativo.")
            : null;
    }

    private static Prioridad CreatePriority(PrioridadParameters parametros, string nombre)
    {
        return new Prioridad
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = nombre,
            Descripción = NormalizeDescription(parametros.Descripción),
            Orden = parametros.Orden,
            EstaActiva = true
        };
    }

    private static void ApplyChanges(Prioridad prioridad, PrioridadParameters parametros, string nombre)
    {
        prioridad.Nombre = nombre;
        prioridad.Descripción = NormalizeDescription(parametros.Descripción);
        prioridad.Orden = parametros.Orden;
    }

    private static string NormalizeName(string nombre)
    {
        return nombre.Trim().ToUpperInvariant();
    }

    private static string? NormalizeDescription(string? descripción)
    {
        return string.IsNullOrWhiteSpace(descripción) ? null : descripción.Trim();
    }

    private static bool IsDefaultPriority(Prioridad prioridad)
    {
        return string.Equals(prioridad.Nombre, DefaultPriorityName, StringComparison.OrdinalIgnoreCase);
    }

    private static PrioridadData ToData(Prioridad prioridad)
    {
        return new PrioridadData(prioridad.UrlId, prioridad.Nombre, prioridad.Descripción, prioridad.EstaActiva, prioridad.Orden);
    }

    private static Result<PrioridadData> PriorityNotFound()
    {
        return Result<PrioridadData>.Fallo(
            CodigosError.PrioridadAdministracionNoEncontrada,
            "La prioridad no existe.");
    }

    private static Result<PrioridadData> PriorityNameConflict()
    {
        return Result<PrioridadData>.Fallo(
            CodigosError.PrioridadNombreDuplicado,
            "Ya existe una prioridad activa con ese nombre.");
    }

    private static Result<PrioridadData> DefaultPriorityProtected<PrioridadData>()
    {
        return Result<PrioridadData>.Fallo(CodigosError.PrioridadMediaProtegida, "La prioridad Media está protegida.");
    }

    private static Result DefaultPriorityProtected()
    {
        return Result.Fallo(CodigosError.PrioridadMediaProtegida, "La prioridad Media está protegida.");
    }
}