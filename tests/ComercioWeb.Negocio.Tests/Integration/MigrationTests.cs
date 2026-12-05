using ComercioWeb.Datos.Context;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class MigrationTests
{
    [Fact]
    public async Task Database_CuandoAplicaMigraciones_CreaElEsquemaCompleto()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.EnsureDeletedAsync(TestContext.Current.CancellationToken);
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);

        IEnumerable<string> migraciones = await context.Database.GetAppliedMigrationsAsync(
            TestContext.Current.CancellationToken);

        Assert.Contains(migraciones, migracion => migracion.EndsWith("_Inicial", StringComparison.Ordinal));
        Assert.Contains(
            migraciones,
            migracion => migracion.EndsWith("_ReferenciasCatalogosOpcionales", StringComparison.Ordinal));
        Assert.Contains(migraciones, migracion => migracion.EndsWith("_Comentarios", StringComparison.Ordinal));
        Assert.True(await context.Database.CanConnectAsync(TestContext.Current.CancellationToken));
        Assert.NotNull(await context.Tickets.ToListAsync(TestContext.Current.CancellationToken));
        Assert.Empty(await context.Comentarios.ToListAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Database_CuandoSeConsultaCompatibilidad_UsaSqlServer2022()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await using var command = context.Database.GetDbConnection().CreateCommand();
        await context.Database.OpenConnectionAsync(TestContext.Current.CancellationToken);
        command.CommandText = "ALTER DATABASE CURRENT SET COMPATIBILITY_LEVEL = 160";
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        command.CommandText = "SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME()";
        object? resultado = await command.ExecuteScalarAsync(TestContext.Current.CancellationToken);

        Assert.Equal(160, Convert.ToInt32(resultado));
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
        string nombreBase = $"ComercioWeb_Migration_{Guid.NewGuid():N}";
        return $"Server=(localdb)\\mssqllocaldb;Database={nombreBase};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
