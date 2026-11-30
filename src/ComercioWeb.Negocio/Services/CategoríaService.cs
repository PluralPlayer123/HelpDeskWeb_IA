using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class CategoríaService(ICategoríaRepository categoríaRepository) : ICategoríaService
{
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
        await categoríaRepository.DeleteAsync(id, cancellationToken);
        return Result.Exito();
    }
}