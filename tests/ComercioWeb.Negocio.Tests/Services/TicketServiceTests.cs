using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Enums;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class TicketServiceTests
{
    private readonly ITicketRepository ticketRepository = Substitute.For<ITicketRepository>();
    private readonly ICategoríaRepository categoríaRepository = Substitute.For<ICategoríaRepository>();
    private readonly IPrioridadRepository prioridadRepository = Substitute.For<IPrioridadRepository>();
    private readonly IUsuarioRepository usuarioRepository = Substitute.For<IUsuarioRepository>();

    [Fact]
    public async Task CreateTicketAsync_CuandoDatosValidos_CreaTicketAbiertoConPrioridadMedia()
    {
        var categoría = new Categoría { Id = 10, EstaActiva = true };
        var prioridad = new Prioridad { Id = 20, Nombre = "Media", EstaActiva = true };
        var solicitante = new Usuario { Id = 30 };
        ConfigurarRelaciones(categoría, prioridad, solicitante);
        var servicio = CrearServicio();
        Ticket? ticketGuardado = null;
        ticketRepository.AddAsync(Arg.Any<Ticket>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                ticketGuardado = callInfo.Arg<Ticket>();
                return Task.CompletedTask;
            });

        Result<TicketCreationResult> resultado = await servicio.CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(ticketGuardado);
        Assert.Equal("Título", ticketGuardado!.Titulo);
        Assert.Equal(EstadoTicket.Abierto, ticketGuardado.Estado);
        Assert.Equal(20, ticketGuardado.PrioridadId);
        Assert.Null(ticketGuardado.AgenteAsignadoId);
    }

    [Theory]
    [InlineData(null, "TICKET_TITULO_OBLIGATORIO")]
    [InlineData("", "TICKET_TITULO_OBLIGATORIO")]
    [InlineData("   ", "TICKET_TITULO_OBLIGATORIO")]
    public async Task CreateTicketAsync_CuandoTituloInvalido_DevuelveError(
        string? titulo,
        string codigo)
    {
        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters(titulo, null, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(codigo, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoTituloSuperaLimite_DevuelveError()
    {
        string titulo = new('A', 151);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters(titulo, null, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.TituloLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoDescripcionSuperaLimite_DevuelveError()
    {
        string descripcion = new('A', 4001);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", descripcion, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.DescripcionLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoFaltaCategoria_DevuelveError()
    {
        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, 0, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CategoriaObligatoria, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoFaltaSolicitante_DevuelveError()
    {
        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, 10, 0, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.SolicitanteObligatorio, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoCategoriaInactiva_DevuelveError()
    {
        ConfigurarRelaciones(new Categoría { Id = 10, EstaActiva = false }, null, null);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CategoriaInactiva, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoSolicitanteNoExiste_DevuelveError()
    {
        categoríaRepository.GetByIdAsync(10, Arg.Any<CancellationToken>())
            .Returns(new Categoría { Id = 10, EstaActiva = true });
        usuarioRepository.GetByIdAsync(30, Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, 10, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.SolicitanteNoEncontrado, resultado.Error);
    }

    private TicketService CrearServicio()
    {
        return new TicketService(
            ticketRepository,
            categoríaRepository,
            prioridadRepository,
            usuarioRepository);
    }

    private void ConfigurarRelaciones(
        Categoría categoría,
        Prioridad? prioridad,
        Usuario? solicitante)
    {
        categoríaRepository.GetByIdAsync(10, Arg.Any<CancellationToken>()).Returns(categoría);
        usuarioRepository.GetByIdAsync(30, Arg.Any<CancellationToken>()).Returns(solicitante);
        prioridadRepository.GetByNombreAsync("Media", Arg.Any<CancellationToken>()).Returns(prioridad);
    }
}
