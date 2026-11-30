using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Interceptors;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class ComercioWebDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_CuandoGuardaTicket_AplicaAuditoriaYRelaciones()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var categoría = new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Soporte",
            EstaActiva = true
        };
        var prioridad = new Prioridad
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Urgente",
            EstaActiva = true,
            Orden = 5
        };
        var solicitante = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "solicitante"
        };
        var agente = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "agente"
        };
        context.AddRange(categoría, prioridad, solicitante, agente);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Problema de acceso",
            CategoriaId = categoría.Id,
            PrioridadId = prioridad.Id,
            SolicitanteId = solicitante.Id,
            AgenteAsignadoId = agente.Id
        };
        context.Tickets.Add(ticket);
        DateTime antes = DateTime.UtcNow;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        DateTime después = DateTime.UtcNow;

        Assert.InRange(ticket.FechaCreacion, antes, después);
        Assert.InRange(ticket.FechaModificacion, antes, después);
        Assert.False(ticket.EstaEliminado);
        Assert.Equal(26, ticket.UrlId.ToString().Length);
        Assert.Equal(agente.Id, ticket.AgenteAsignadoId);
    }

    [Fact]
    public async Task SaveChangesAsync_CuandoEliminaTicket_AplicaBorradoLogicoYFiltro()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var categoría = new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Categoría eliminable",
            EstaActiva = true
        };
        context.Categorías.Add(categoría);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var solicitante = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "solicitante-eliminable"
        };
        context.Users.Add(solicitante);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Ticket eliminable",
            CategoriaId = categoría.Id,
            PrioridadId = 1,
            SolicitanteId = solicitante.Id
        };
        context.Entry(ticket).State = EntityState.Added;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Ticket? visible = await context.Tickets.SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);
        Ticket? eliminado = await context.Tickets.IgnoreQueryFilters().SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);

        Assert.Null(visible);
        Assert.NotNull(eliminado);
        Assert.True(eliminado!.EstaEliminado);
        Assert.NotNull(eliminado.FechaEliminacion);
    }

    private static ComercioWebDbContext CrearContexto()
    {
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        var interceptor = new AuditoriaInterceptor(usuarioActual);
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer(ObtenerCadenaConexion())
            .AddInterceptors(interceptor)
            .Options;
        return new ComercioWebDbContext(options);
    }

    private static string ObtenerCadenaConexion()
    {
        string nombreBase = $"ComercioWeb_Integration_{Guid.NewGuid():N}";
        return $"Server=(localdb)\\mssqllocaldb;Database={nombreBase};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
