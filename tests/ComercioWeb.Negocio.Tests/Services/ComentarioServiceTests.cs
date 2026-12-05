using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Enums;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class ComentarioServiceTests
{
    private readonly IComentarioRepository _comentarioRepository = Substitute.For<IComentarioRepository>();

    [Fact]
    public async Task GetPageAsync_CuandoSolicitanteEsPropietario_LeeComentariosDeTicketCerrado()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Cerrado);
        var query = new ComentarioQuery(2);
        var página = new PagedResult<ComentarioData>([], 2, 10, 12);
        _comentarioRepository.GetPageAsync(ticketUrlId, query, 10, Arg.Any<CancellationToken>()).Returns(página);

        Result<PagedResult<ComentarioData>> resultado = await CrearServicio().GetPageAsync(
            ticketUrlId, query, 30, false, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(página, resultado.Valor);
        await _comentarioRepository.Received(1).GetPageAsync(
            ticketUrlId, query, 10, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetPageAsync_CuandoNoEsPropietarioNiAdministrador_RechazaAcceso()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Abierto);

        Result<PagedResult<ComentarioData>> resultado = await CrearServicio().GetPageAsync(
            ticketUrlId, new ComentarioQuery(), 31, false, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await _comentarioRepository.DidNotReceive().GetPageAsync(
            Arg.Any<System.Ulid>(), Arg.Any<ComentarioQuery>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPageAsync_CuandoEsAdministrador_PermiteLeerTicketAjeno()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Abierto);
        _comentarioRepository.GetPageAsync(
                ticketUrlId, Arg.Any<ComentarioQuery>(), 10, Arg.Any<CancellationToken>())
            .Returns(new PagedResult<ComentarioData>([], 1, 10, 0));

        Result<PagedResult<ComentarioData>> resultado = await CrearServicio().GetPageAsync(
            ticketUrlId, new ComentarioQuery(), 1, true, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
    }

    [Fact]
    public async Task GetPageAsync_CuandoPaginaEsInvalida_NoConsultaRepositorio()
    {
        Result<PagedResult<ComentarioData>> resultado = await CrearServicio().GetPageAsync(
            System.Ulid.NewUlid(), new ComentarioQuery(0), 30, false, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PaginaInvalida, resultado.Error);
        await _comentarioRepository.DidNotReceive().GetTicketDataAsync(
            Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_CuandoContenidoEstaVacio_DevuelveError(string? contenido)
    {
        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(System.Ulid.NewUlid(), contenido, 30, false),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.ComentarioContenidoObligatorio, resultado.Error);
        await _comentarioRepository.DidNotReceive().AddAsync(
            Arg.Any<Comentario>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoContenidoRecortadoSuperaLimite_DevuelveError()
    {
        string contenido = $"  {new string('a', 501)}  ";

        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(System.Ulid.NewUlid(), contenido, 30, false),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.ComentarioContenidoLongitudInvalida, resultado.Error);
        await _comentarioRepository.DidNotReceive().GetTicketDataAsync(
            Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoSolicitanteEsPropietario_RecortaContenidoYAsignaAutorAutenticado()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.EnProgreso);

        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(ticketUrlId, "  comentario  ", 30, false),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await _comentarioRepository.Received(1).AddAsync(
            Arg.Is<Comentario>(comentario => comentario.TicketId == 100
                && comentario.UsuarioId == 30
                && comentario.Contenido == "comentario"
                && comentario.UrlId != default),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CreateAsync_CuandoEsAdministrador_PermiteComentarEnTicketAjeno()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Abierto);

        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(ticketUrlId, "comentario", 1, true),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await _comentarioRepository.Received(1).AddAsync(
            Arg.Is<Comentario>(comentario => comentario.UsuarioId == 1),
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CreateAsync_CuandoNoEsPropietarioNiAdministrador_RechazaAlta()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Abierto);

        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(ticketUrlId, "comentario", 31, false),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await _comentarioRepository.DidNotReceive().AddAsync(
            Arg.Any<Comentario>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(EstadoTicket.Resuelto)]
    [InlineData(EstadoTicket.Cerrado)]
    public async Task CreateAsync_CuandoTicketEstaCerrado_RechazaAlta(EstadoTicket estado)
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, estado);

        Result resultado = await CrearServicio().CreateAsync(
            new ComentarioCreationParameters(ticketUrlId, "comentario", 30, false),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketEstadoNoPermitido, resultado.Error);
        await _comentarioRepository.DidNotReceive().AddAsync(
            Arg.Any<Comentario>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoNoEsAdministrador_RechazaEliminacion()
    {
        Result resultado = await CrearServicio().DeleteAsync(
            System.Ulid.NewUlid(), System.Ulid.NewUlid(), false, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.TicketAccesoNoAutorizado, resultado.Error);
        await _comentarioRepository.DidNotReceive().GetTicketDataAsync(
            Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoComentarioNoPerteneceAlTicket_DevuelveNoEncontrado()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid comentarioUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Cerrado);
        _comentarioRepository.DeleteAsync(ticketUrlId, comentarioUrlId, Arg.Any<CancellationToken>()).Returns(false);

        Result resultado = await CrearServicio().DeleteAsync(
            ticketUrlId, comentarioUrlId, true, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.ComentarioNoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task DeleteAsync_CuandoEsAdministrador_EliminaComentarioDelTicket()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        System.Ulid comentarioUrlId = System.Ulid.NewUlid();
        ConfigurarTicket(ticketUrlId, 30, EstadoTicket.Abierto);
        _comentarioRepository.DeleteAsync(ticketUrlId, comentarioUrlId, Arg.Any<CancellationToken>()).Returns(true);

        Result resultado = await CrearServicio().DeleteAsync(
            ticketUrlId, comentarioUrlId, true, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await _comentarioRepository.Received(1).DeleteAsync(
            ticketUrlId, comentarioUrlId, TestContext.Current.CancellationToken);
    }

    private void ConfigurarTicket(System.Ulid ticketUrlId, int solicitanteId, EstadoTicket estado)
    {
        _comentarioRepository.GetTicketDataAsync(ticketUrlId, Arg.Any<CancellationToken>())
            .Returns(new ComentarioTicketData(100, solicitanteId, estado));
    }

    private IComentarioService CrearServicio()
    {
        return new ComentarioService(_comentarioRepository);
    }
}
