using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class CategoríaService(ICategoríaRepository categoríaRepository) : ICategoríaService
{
    private const int PageSize = 10;
    private const int MaxNameLength = 150;
    private const int MaxDescriptionLength = 4000;

    public async Task<Result<PagedResult<CategoríaData>>> GetPageAsync(
        CategoríasQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PageNumber < 1)
        {
            return Result<PagedResult<CategoríaData>>.Fallo(
                CodigosError.CategoriaOrdenInvalido,
                "El número de página debe ser mayor que cero.");
        }

        PagedResult<CategoríaData> página = await categoríaRepository.GetPageAsync(
            query,
            PageSize,
            cancellationToken);
        return Result<PagedResult<CategoríaData>>.Exito(página);
    }

    public async Task<Result<IReadOnlyCollection<CategoríaData>>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<CategoríaData> categorías = await categoríaRepository.GetActiveAsync(cancellationToken);
        return Result<IReadOnlyCollection<CategoríaData>>.Exito(categorías);
    }

    public async Task<Result<CategoríaData>> GetByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        Categoría? categoría = await categoríaRepository.GetByUrlIdAsync(urlId, cancellationToken);
        return categoría is null
            ? CategoryNotFound()
            : Result<CategoríaData>.Exito(ToData(categoría));
    }

    public async Task<Result<CategoríaData>> CreateAsync(
        CategoríaParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validation = Validate(parametros);
        if (validation is not null)
        {
            return Result<CategoríaData>.Fallo(validation.Error!, validation.Mensaje);
        }

        string nombre = parametros.Nombre!.Trim();
        if (await categoríaRepository.ExistsActiveNameAsync(
                NormalizeName(nombre),
                cancellationToken: cancellationToken))
        {
            return CategoryNameConflict();
        }

        Categoría categoría = CreateCategory(parametros, nombre);
        System.Ulid urlId = await categoríaRepository.AddAsync(categoría, cancellationToken);
        categoría.UrlId = urlId;
        return Result<CategoríaData>.Exito(ToData(categoría));
    }

    public async Task<Result<CategoríaData>> UpdateAsync(
        System.Ulid urlId,
        CategoríaParameters parametros,
        CancellationToken cancellationToken = default)
    {
        Result? validation = Validate(parametros);
        if (validation is not null)
        {
            return Result<CategoríaData>.Fallo(validation.Error!, validation.Mensaje);
        }

        Categoría? categoría = await categoríaRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (categoría is null)
        {
            return CategoryNotFound();
        }

        string nombre = parametros.Nombre!.Trim();
        if (await categoríaRepository.ExistsActiveNameAsync(NormalizeName(nombre), urlId, cancellationToken))
        {
            return CategoryNameConflict();
        }

        ApplyChanges(categoría, parametros, nombre);
        await categoríaRepository.UpdateAsync(categoría, cancellationToken);
        return Result<CategoríaData>.Exito(ToData(categoría));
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
        Categoría? categoría = await categoríaRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (categoría is null)
        {
            return Result.Exito();
        }

        await categoríaRepository.DeleteAsync(urlId, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> ValidateActiveAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoría = await categoríaRepository.GetByIdAsync(id, cancellationToken);
        if (categoría is null)
        {
            return Result.Fallo(CodigosError.CategoriaNoEncontrada, "La categoría indicada no existe.");
        }

        return categoría.EstaActiva && !categoría.EstaEliminado
            ? Result.Exito()
            : Result.Fallo(CodigosError.CategoriaInactiva, "La categoría indicada no está activa.");
    }

    public async Task<Result> DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoría = await categoríaRepository.GetByIdAsync(id, cancellationToken);
        if (categoría is null)
        {
            return Result.Fallo(
                CodigosError.CategoriaNoEncontradaParaDesactivar,
                "La categoría indicada no existe.");
        }

        if (!categoría.EstaActiva || categoría.EstaEliminado)
        {
            return Result.Exito();
        }

        categoría.EstaActiva = false;
        await categoríaRepository.UpdateAsync(categoría, cancellationToken);
        return Result.Exito();
    }

    private static string NormalizeName(string nombre)
    {
        return nombre.Trim().ToUpperInvariant();
    }

    private async Task<Result> SetActiveAsync(
        System.Ulid urlId,
        bool estaActiva,
        CancellationToken cancellationToken)
    {
        Categoría? categoría = await categoríaRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (categoría is null)
        {
            return Result.Fallo(CodigosError.CategoriaAdministracionNoEncontrada, "La categoría no existe.");
        }

        if (categoría.EstaActiva == estaActiva)
        {
            return Result.Exito();
        }

        categoría.EstaActiva = estaActiva;
        await categoríaRepository.UpdateAsync(categoría, cancellationToken);
        return Result.Exito();
    }

    private static Result? Validate(CategoríaParameters parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Nombre))
        {
            return Result.Fallo(CodigosError.CategoriaNombreObligatorio, "El nombre de la categoría es obligatorio.");
        }

        if (parametros.Nombre.Trim().Length > MaxNameLength)
        {
            return Result.Fallo(CodigosError.CategoriaNombreLongitudInvalida, "El nombre no puede superar 150 caracteres.");
        }

        if (parametros.Descripción?.Length > MaxDescriptionLength)
        {
            return Result.Fallo(
                CodigosError.CategoriaDescripcionLongitudInvalida,
                "La descripción no puede superar 4000 caracteres.");
        }

        return parametros.Orden < 0
            ? Result.Fallo(CodigosError.CategoriaOrdenInvalido, "El orden no puede ser negativo.")
            : null;
    }

    private static Categoría CreateCategory(CategoríaParameters parametros, string nombre)
    {
        return new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = nombre,
            Descripción = NormalizeDescription(parametros.Descripción),
            Orden = parametros.Orden,
            EstaActiva = true
        };
    }

    private static void ApplyChanges(Categoría categoría, CategoríaParameters parametros, string nombre)
    {
        categoría.Nombre = nombre;
        categoría.Descripción = NormalizeDescription(parametros.Descripción);
        categoría.Orden = parametros.Orden;
    }

    private static string? NormalizeDescription(string? descripción)
    {
        return string.IsNullOrWhiteSpace(descripción) ? null : descripción.Trim();
    }

    private static CategoríaData ToData(Categoría categoría)
    {
        return new CategoríaData(categoría.UrlId, categoría.Nombre, categoría.Descripción, categoría.EstaActiva, categoría.Orden);
    }

    private static Result<CategoríaData> CategoryNotFound()
    {
        return Result<CategoríaData>.Fallo(
            CodigosError.CategoriaAdministracionNoEncontrada,
            "La categoría no existe.");
    }

    private static Result<CategoríaData> CategoryNameConflict()
    {
        return Result<CategoríaData>.Fallo(
            CodigosError.CategoriaNombreDuplicado,
            "Ya existe una categoría activa con ese nombre.");
    }
}