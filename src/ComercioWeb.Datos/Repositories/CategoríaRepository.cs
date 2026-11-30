using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class CategoríaRepository(ComercioWebDbContext context) : ICategoríaRepository
{
    public Task<Categoría?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Categorías.SingleOrDefaultAsync(
            categoría => categoría.Id == id,
            cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Categoría? categoría = await context.Categorías
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (categoría is null || categoría.EstaEliminado)
        {
            return;
        }

        context.Categorías.Remove(categoría);
        await context.SaveChangesAsync(cancellationToken);
    }
}
