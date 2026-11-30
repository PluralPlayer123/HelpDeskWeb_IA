using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class PrioridadSeedTests
{
    [Fact]
    public async Task MigrateAsync_CuandoSeEjecuta_RepiteLaSemillaSinDuplicar()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.EnsureDeletedAsync(TestContext.Current.CancellationToken);
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);

        List<Prioridad> prioridades = await context.Prioridades
            .OrderBy(prioridad => prioridad.Orden)
            .ToListAsync(TestContext.Current.CancellationToken);

        Assert.Equal(4, prioridades.Count);
        Assert.Equal(
            ["Baja", "Media", "Alta", "Crítica"],
            prioridades.Select(prioridad => prioridad.Nombre).ToArray());
        Assert.Equal([1, 2, 3, 4], prioridades.Select(prioridad => prioridad.Orden).ToArray());
        Assert.All(prioridades, prioridad => Assert.True(prioridad.EstaActiva));
    }

    private static ComercioWebDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer(ObtenerCadenaConexion())
            .Options;
        return new ComercioWebDbContext(options);
    }

    private static string ObtenerCadenaConexion()
    {
        return "Server=(localdb)\\mssqllocaldb;Database=ComercioWeb_Integration;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
