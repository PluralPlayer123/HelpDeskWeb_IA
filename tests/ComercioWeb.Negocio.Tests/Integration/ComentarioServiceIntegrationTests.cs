using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Interceptors;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class ComentarioServiceIntegrationTests
{
    [Fact]
    public async Task ComentarioService_CuandoCreaYConsulta_PersisteContenidoYAutor()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var solicitante = new Usuario { UrlId = System.Ulid.NewUlid(), UserName = "solicitante-comentarios" };
        context.Users.Add(solicitante);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Ticket de integración",
            SolicitanteId = solicitante.Id
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var servicio = new ComentarioService(new ComentarioRepository(context));

        var parametros = new ComentarioCreationParameters(ticket.UrlId, "  comentario integrado  ", solicitante.Id, false);
        var creado = await servicio.CreateAsync(parametros, TestContext.Current.CancellationToken);
        var consulta = await servicio.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(), solicitante.Id, false, TestContext.Current.CancellationToken);

        Assert.True(creado.EsExito);
        Assert.True(consulta.EsExito);
        ComentarioData comentario = Assert.Single(consulta.Valor!.Items);
        Assert.Equal("comentario integrado", comentario.Contenido);
        Assert.Equal("solicitante-comentarios", comentario.NombreUsuario);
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
        string nombreBase = $"ComercioWeb_ComentarioService_{Guid.NewGuid():N}";
        return $"Server=(localdb)\\mssqllocaldb;Database={nombreBase};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
