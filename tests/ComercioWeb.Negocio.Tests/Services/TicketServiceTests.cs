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
            new TicketCreationParameters("Título", null, null, categoría.UrlId, 30, null),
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
            new TicketCreationParameters(titulo, null, null, System.Ulid.NewUlid(), 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(codigo, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoTituloSuperaLimite_DevuelveError()
    {
        string titulo = new('A', 151);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters(titulo, null, null, System.Ulid.NewUlid(), 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.TituloLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoDescripcionSuperaLimite_DevuelveError()
    {
        string descripcion = new('A', 4001);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", descripcion, null, System.Ulid.NewUlid(), 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.DescripcionLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoCategoriaEsOpcional_CreaTicketSinCategoria()
    {
        var prioridad = new Prioridad { Id = 20, Nombre = "Media", EstaActiva = true };
        var solicitante = new Usuario { Id = 30 };
        prioridadRepository.GetByNombreAsync("Media", Arg.Any<CancellationToken>()).Returns(prioridad);
        usuarioRepository.GetByIdAsync(30, Arg.Any<CancellationToken>()).Returns(solicitante);
        Ticket? ticketGuardado = null;
        ticketRepository.AddAsync(Arg.Any<Ticket>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                ticketGuardado = callInfo.Arg<Ticket>();
                return Task.CompletedTask;
            });

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, null, 30, null),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(ticketGuardado);
        Assert.Null(ticketGuardado!.CategoriaId);
        Assert.Equal(20, ticketGuardado.PrioridadId);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoFaltaSolicitante_DevuelveError()
    {
        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, System.Ulid.NewUlid(), 0, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.SolicitanteObligatorio, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoCategoriaInactiva_DevuelveError()
    {
        Categoría categoría = new() { Id = 10, EstaActiva = false };
        ConfigurarRelaciones(categoría, null, null);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, categoría.UrlId, 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CategoriaInactiva, resultado.Error);
    }

    [Fact]
    public async Task CreateTicketAsync_CuandoSolicitanteNoExiste_DevuelveError()
    {
        categoríaRepository.GetByUrlIdAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>())
            .Returns(new Categoría { Id = 10, EstaActiva = true });
        usuarioRepository.GetByIdAsync(30, Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);

        Result<TicketCreationResult> resultado = await CrearServicio().CreateTicketAsync(
            new TicketCreationParameters("Título", null, null, System.Ulid.NewUlid(), 30, null),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.SolicitanteNoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task GetPageAsync_CuandoNoEsAdministrador_FiltraPorSolicitanteYPaginaDeDiez()
    {
        var página = new PagedResult<TicketListItemData>([], 2, 10, 12);
        ticketRepository.GetPageAsync(Arg.Any<TicketsQuery>(), Arg.Any<int?>(), 10, Arg.Any<CancellationToken>())
            .Returns(página);

        Result<PagedResult<TicketListItemData>> resultado = await CrearServicio().GetPageAsync(
            new TicketsQuery(2, "acceso"),
            30,
            false,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(página, resultado.Valor);
        await ticketRepository.Received(1).GetPageAsync(
            new TicketsQuery(2, "acceso"),
            30,
            10,
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetPageAsync_CuandoEsAdministrador_NoRestringePorSolicitante()
    {
        ticketRepository.GetPageAsync(Arg.Any<TicketsQuery>(), Arg.Any<int?>(), 10, Arg.Any<CancellationToken>())
            .Returns(new PagedResult<TicketListItemData>([], 1, 10, 0));

        Result<PagedResult<TicketListItemData>> resultado = await CrearServicio().GetPageAsync(
            new TicketsQuery(),
            1,
            true,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await ticketRepository.Received(1).GetPageAsync(
            new TicketsQuery(),
            null,
            10,
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetPageAsync_CuandoPaginaEsInvalida_NoConsultaRepositorio()
    {
        Result<PagedResult<TicketListItemData>> resultado = await CrearServicio().GetPageAsync(
            new TicketsQuery(0),
            30,
            false,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PaginaInvalida, resultado.Error);
        await ticketRepository.DidNotReceive().GetPageAsync(
            Arg.Any<TicketsQuery>(), Arg.Any<int?>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDetailsAsync_CuandoSolicitanteEsPropietario_DevuelveDetalle()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var ticket = new Ticket { UrlId = urlId, SolicitanteId = 30 };
        var detalle = new TicketDetailsData(urlId, "Acceso", null, "Abierto", "solicitante", DateTime.UtcNow,
            null, null, "Media", null, null, null);
        ticketRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(ticket);
        ticketRepository.GetDetailsByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(detalle);

        Result<TicketDetailsData> resultado = await CrearServicio().GetDetailsAsync(
            urlId,
            30,
            false,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(detalle, resultado.Valor);
    }

    [Fact]
    public async Task GetDetailsAsync_CuandoSolicitanteNoEsPropietario_RechazaAcceso()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        ticketRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Ticket { UrlId = urlId, SolicitanteId = 30 });

        Result<TicketDetailsData> resultado = await CrearServicio().GetDetailsAsync(
            urlId,
            31,
            false,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await ticketRepository.DidNotReceive().GetDetailsByUrlIdAsync(urlId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDetailsAsync_CuandoEsAdministrador_PermiteConsultarTicketAjeno()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var detalle = new TicketDetailsData(urlId, "Acceso", null, "Abierto", "solicitante", DateTime.UtcNow,
            null, null, null, null, null, null);
        ticketRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Ticket { UrlId = urlId, SolicitanteId = 30 });
        ticketRepository.GetDetailsByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(detalle);

        Result<TicketDetailsData> resultado = await CrearServicio().GetDetailsAsync(
            urlId,
            1,
            true,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(detalle, resultado.Valor);
    }

    [Fact]
    public async Task UpdateAsync_CuandoEsAdministrador_ActualizaCamposSinModificarCreadorNiEstado()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var ticket = new Ticket { UrlId = urlId, Titulo = "Anterior", SolicitanteId = 30, PrioridadId = 20 };
        ticketRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(ticket);
        ticketRepository.UpdateAsync(Arg.Any<Ticket>(), Arg.Any<CancellationToken>()).Returns(true);
        System.Ulid categoriaUrlId = System.Ulid.NewUlid();
        System.Ulid prioridadUrlId = System.Ulid.NewUlid();
        System.Ulid destinatarioUrlId = System.Ulid.NewUlid();
        categoríaRepository.GetByUrlIdAsync(categoriaUrlId, Arg.Any<CancellationToken>())
            .Returns(new Categoría { Id = 10, UrlId = categoriaUrlId, EstaActiva = true });
        prioridadRepository.GetByUrlIdAsync(prioridadUrlId, Arg.Any<CancellationToken>())
            .Returns(new Prioridad { Id = 21, UrlId = prioridadUrlId, EstaActiva = true });
        usuarioRepository.GetTicketRecipientByUrlIdAsync(destinatarioUrlId, Arg.Any<CancellationToken>())
            .Returns(new TicketRecipientData(31, destinatarioUrlId, "agente"));

        Result resultado = await CrearServicio().UpdateAsync(
            urlId,
            new TicketUpdateParameters(" Nuevo ", "  Detalle  ", prioridadUrlId, categoriaUrlId, destinatarioUrlId),
            true,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal("Nuevo", ticket.Titulo);
        Assert.Equal("Detalle", ticket.Descripcion);
        Assert.Equal(21, ticket.PrioridadId);
        Assert.Equal(10, ticket.CategoriaId);
        Assert.Equal(31, ticket.AgenteAsignadoId);
        Assert.Equal(30, ticket.SolicitanteId);
        Assert.Equal(EstadoTicket.Abierto, ticket.Estado);
        await ticketRepository.Received(1).UpdateAsync(ticket, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task UpdateAsync_CuandoNoEsAdministrador_RechazaSinConsultarRepositorio()
    {
        Result resultado = await CrearServicio().UpdateAsync(
            System.Ulid.NewUlid(),
            new TicketUpdateParameters("Nuevo", null, System.Ulid.NewUlid(), null, null),
            false,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await ticketRepository.DidNotReceive().GetByUrlIdAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoTicketNoExiste_DevuelveError()
    {
        Result resultado = await CrearServicio().UpdateAsync(
            System.Ulid.NewUlid(),
            new TicketUpdateParameters("Nuevo", null, System.Ulid.NewUlid(), null, null),
            true,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketNoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task DeleteAsync_CuandoEsAdministrador_EliminaTicket()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        ticketRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Ticket { UrlId = urlId });

        Result resultado = await CrearServicio().DeleteAsync(urlId, true, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await ticketRepository.Received(1).DeleteAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoEsAdministrador_RechazaLaOperacion()
    {
        System.Ulid urlId = System.Ulid.NewUlid();

        Result resultado = await CrearServicio().DeleteAsync(urlId, false, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await ticketRepository.DidNotReceive().DeleteAsync(urlId, Arg.Any<CancellationToken>());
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
        categoríaRepository.GetByUrlIdAsync(categoría.UrlId, Arg.Any<CancellationToken>()).Returns(categoría);
        usuarioRepository.GetByIdAsync(30, Arg.Any<CancellationToken>()).Returns(solicitante);
        prioridadRepository.GetByNombreAsync("Media", Arg.Any<CancellationToken>()).Returns(prioridad);
    }
}
