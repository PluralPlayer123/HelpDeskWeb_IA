using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class PrioridadRepository(ComercioWebDbContext context) : IPrioridadRepository
{
    private const string DefaultPriorityName = "Media";

    public Task<Prioridad?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Prioridades.SingleOrDefaultAsync(
            prioridad => prioridad.Id == id,
            cancellationToken);
    }

    public Task<Prioridad?> GetByUrlIdAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        return context.Prioridades.SingleOrDefaultAsync(prioridad => prioridad.UrlId == urlId, cancellationToken);
    }

    public async Task<PagedResult<PrioridadData>> GetPageAsync(
        PrioridadesQuery query,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Prioridad> prioridades = context.Prioridades;
        if (query.EstaActiva.HasValue)
        {
            prioridades = prioridades.Where(prioridad => prioridad.EstaActiva == query.EstaActiva.Value);
        }

        prioridades = prioridades.OrderBy(prioridad => prioridad.Orden)
            .ThenBy(prioridad => prioridad.Nombre)
            .ThenBy(prioridad => prioridad.UrlId);
        int totalCount = await prioridades.CountAsync(cancellationToken);
        List<PrioridadData> items = await prioridades
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(prioridad => new PrioridadData(
                prioridad.UrlId,
                prioridad.Nombre,
                prioridad.Descripción,
                prioridad.EstaActiva,
                prioridad.Orden))
            .ToListAsync(cancellationToken);
        return new PagedResult<PrioridadData>(items, query.PageNumber, pageSize, totalCount);
    }

    public async Task<IReadOnlyCollection<PrioridadData>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await context.Prioridades
            .AsNoTracking()
            .Where(prioridad => prioridad.EstaActiva)
            .OrderBy(prioridad => prioridad.Orden)
            .ThenBy(prioridad => prioridad.Nombre)
            .ThenBy(prioridad => prioridad.UrlId)
            .Select(prioridad => new PrioridadData(
                prioridad.UrlId,
                prioridad.Nombre,
                prioridad.Descripción,
                prioridad.EstaActiva,
                prioridad.Orden))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsActiveNameAsync(
        string normalizedName,
        System.Ulid? excludedUrlId = null,
        CancellationToken cancellationToken = default)
    {
        return context.Prioridades.AnyAsync(
            prioridad => prioridad.EstaActiva
                && prioridad.Nombre == normalizedName
                && (excludedUrlId == null || prioridad.UrlId != excludedUrlId),
            cancellationToken);
    }

    public async Task<System.Ulid> AddAsync(Prioridad prioridad, CancellationToken cancellationToken = default)
    {
        context.Prioridades.Add(prioridad);
        await context.SaveChangesAsync(cancellationToken);
        return prioridad.UrlId;
    }

    public async Task<bool> UpdateAsync(Prioridad prioridad, CancellationToken cancellationToken = default)
    {
        bool esMedia = await context.Prioridades
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AnyAsync(
                existente => existente.UrlId == prioridad.UrlId && existente.Nombre == DefaultPriorityName,
                cancellationToken);
        if (esMedia)
        {
            return false;
        }

        context.Prioridades.Update(prioridad);
        return await context.SaveChangesAsync(cancellationToken) > 0;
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

    public async Task DeleteAsync(System.Ulid urlId, CancellationToken cancellationToken = default)
    {
        await context.Prioridades
            .Where(prioridad => prioridad.UrlId == urlId && prioridad.Nombre != DefaultPriorityName)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
