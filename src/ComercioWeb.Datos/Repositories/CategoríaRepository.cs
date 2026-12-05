using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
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

    public Task<Categoría?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        return context.Categorías.SingleOrDefaultAsync(categoría => categoría.UrlId == urlId, cancellationToken);
    }

    public async Task<PagedResult<CategoríaData>> GetPageAsync(
        CategoríasQuery query,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Categoría> consulta = context.Categorías;
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string búsqueda = query.Search.Trim();
            consulta = consulta.Where(categoría => categoría.Nombre.Contains(búsqueda));
        }

        if (query.EstaActiva.HasValue)
        {
            consulta = consulta.Where(categoría => categoría.EstaActiva == query.EstaActiva.Value);
        }

        IQueryable<Categoría> categorías = consulta.OrderBy(categoría => categoría.Orden)
            .ThenBy(categoría => categoría.Nombre)
            .ThenBy(categoría => categoría.UrlId);
        int totalCount = await categorías.CountAsync(cancellationToken);
        List<CategoríaData> items = await categorías
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(categoría => new CategoríaData(
                categoría.UrlId,
                categoría.Nombre,
                categoría.Descripción,
                categoría.EstaActiva,
                categoría.Orden))
            .ToListAsync(cancellationToken);
        return new PagedResult<CategoríaData>(items, query.PageNumber, pageSize, totalCount);
    }

    public async Task<IReadOnlyCollection<CategoríaData>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await context.Categorías
            .AsNoTracking()
            .Where(categoría => categoría.EstaActiva)
            .OrderBy(categoría => categoría.Orden)
            .ThenBy(categoría => categoría.Nombre)
            .ThenBy(categoría => categoría.UrlId)
            .Select(categoría => new CategoríaData(
                categoría.UrlId,
                categoría.Nombre,
                categoría.Descripción,
                categoría.EstaActiva,
                categoría.Orden))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsActiveNameAsync(
        string normalizedName,
        System.Ulid? excludedUrlId = null,
        CancellationToken cancellationToken = default)
    {
        return context.Categorías.AnyAsync(
            categoría => categoría.EstaActiva
                && categoría.Nombre.ToUpper() == normalizedName
                && (excludedUrlId == null || categoría.UrlId != excludedUrlId),
            cancellationToken);
    }

    public async Task<System.Ulid> AddAsync(Categoría categoría, CancellationToken cancellationToken = default)
    {
        context.Categorías.Add(categoría);
        await context.SaveChangesAsync(cancellationToken);
        return categoría.UrlId;
    }

    public async Task<bool> UpdateAsync(Categoría categoría, CancellationToken cancellationToken = default)
    {
        context.Categorías.Update(categoría);
        return await context.SaveChangesAsync(cancellationToken) > 0;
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

    public async Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        await context.Categorías
            .Where(categoría => categoría.UrlId == urlId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
