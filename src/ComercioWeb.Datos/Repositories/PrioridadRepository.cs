using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class PrioridadRepository(ComercioWebDbContext context) : IPrioridadRepository
{
    public Task<Prioridad?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Prioridades.SingleOrDefaultAsync(
            prioridad => prioridad.Id == id,
            cancellationToken);
    }

    public Task<Prioridad?> GetByNombreAsync(
        string nombre,
        CancellationToken cancellationToken = default)
    {
        return context.Prioridades.SingleOrDefaultAsync(
            prioridad => prioridad.Nombre == nombre,
            cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Prioridad? prioridad = await context.Prioridades
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (prioridad is null || prioridad.EstaEliminado)
        {
            return;
        }

        context.Prioridades.Remove(prioridad);
        await context.SaveChangesAsync(cancellationToken);
    }
}
