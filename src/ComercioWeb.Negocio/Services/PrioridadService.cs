using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class PrioridadService(IPrioridadRepository prioridadRepository) : IPrioridadService
{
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

        prioridad.EstaActiva = false;
        await prioridadRepository.DeleteAsync(id, cancellationToken);
        return Result.Exito();
    }
}