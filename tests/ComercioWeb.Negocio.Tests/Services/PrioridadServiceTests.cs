using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class PrioridadServiceTests
{
    private readonly IPrioridadRepository prioridadRepository = Substitute.For<IPrioridadRepository>();

    [Fact]
    public async Task ValidateActiveAsync_CuandoPrioridadActiva_DevuelveExito()
    {
        prioridadRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Prioridad { Id = 1, EstaActiva = true });
        var servicio = new PrioridadService(prioridadRepository);

        Result resultado = await servicio.ValidateActiveAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
    }

    [Fact]
    public async Task ValidateActiveAsync_CuandoPrioridadInactiva_DevuelveError()
    {
        prioridadRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Prioridad { Id = 1, EstaActiva = false });
        var servicio = new PrioridadService(prioridadRepository);

        Result resultado = await servicio.ValidateActiveAsync(1, TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.PrioridadInactiva, resultado.Error);
    }

    [Fact]
    public async Task DeactivateAsync_CuandoPrioridadActiva_DesactivaYEliminaLogicamente()
    {
        var prioridad = new Prioridad { Id = 1, EstaActiva = true };
        prioridadRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(prioridad);
        var servicio = new PrioridadService(prioridadRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.False(prioridad.EstaActiva);
        await prioridadRepository.Received(1).DeleteAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeactivateAsync_CuandoYaEstaInactiva_NoRepiteEliminacion()
    {
        var prioridad = new Prioridad { Id = 1, EstaActiva = false };
        prioridadRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(prioridad);
        var servicio = new PrioridadService(prioridadRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await prioridadRepository.DidNotReceive().DeleteAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPageAsync_CuandoConsultaPaginaValida_UsaDiezElementos()
    {
        PagedResult<PrioridadData> página = new([], 2, 10, 0);
        prioridadRepository.GetPageAsync(Arg.Any<PrioridadesQuery>(), 10, Arg.Any<CancellationToken>())
            .Returns(página);
        var servicio = CrearServicio();

        Result<PagedResult<PrioridadData>> resultado = await servicio.GetPageAsync(
            new PrioridadesQuery(2),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(página, resultado.Valor);
    }

    [Fact]
    public async Task GetPageAsync_CuandoPaginaEsInvalida_NoConsultaRepositorio()
    {
        Result<PagedResult<PrioridadData>> resultado = await CrearServicio().GetPageAsync(
            new PrioridadesQuery(0),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.PrioridadOrdenInvalido, resultado.Error);
        await prioridadRepository.DidNotReceive().GetPageAsync(
            Arg.Any<PrioridadesQuery>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null, "PRIORIDAD_NOMBRE_OBLIGATORIO")]
    [InlineData("   ", "PRIORIDAD_NOMBRE_OBLIGATORIO")]
    public async Task CreateAsync_CuandoNombreFalta_DevuelveError(string? nombre, string error)
    {
        Result<PrioridadData> resultado = await CrearServicio().CreateAsync(
            new PrioridadParameters(nombre, null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(error, resultado.Error);
        await prioridadRepository.DidNotReceive().AddAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoLongitudesSuperanLimites_DevuelveError()
    {
        Result<PrioridadData> nombreLargo = await CrearServicio().CreateAsync(
            new PrioridadParameters(new string('A', 151), null, 0),
            TestContext.Current.CancellationToken);
        Result<PrioridadData> descripciónLarga = await CrearServicio().CreateAsync(
            new PrioridadParameters("Alta", new string('A', 4001), 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PrioridadNombreLongitudInvalida, nombreLargo.Error);
        Assert.Equal(CodigosError.PrioridadDescripcionLongitudInvalida, descripciónLarga.Error);
        await prioridadRepository.DidNotReceive().AddAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoOrdenEsNegativo_DevuelveError()
    {
        Result<PrioridadData> resultado = await CrearServicio().CreateAsync(
            new PrioridadParameters("Alta", null, -1),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PrioridadOrdenInvalido, resultado.Error);
        await prioridadRepository.DidNotReceive().AddAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoNombreDuplicadoIgnorandoCasing_DevuelveError()
    {
        prioridadRepository.ExistsActiveNameAsync("ALTA", null, Arg.Any<CancellationToken>()).Returns(true);

        Result<PrioridadData> resultado = await CrearServicio().CreateAsync(
            new PrioridadParameters(" alta ", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PrioridadNombreDuplicado, resultado.Error);
        await prioridadRepository.DidNotReceive().AddAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoParametrosValidos_CreaPrioridadNormalizada()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        prioridadRepository.AddAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>()).Returns(urlId);

        Result<PrioridadData> resultado = await CrearServicio().CreateAsync(
            new PrioridadParameters(" Alta ", "  Descripción  ", 3),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(urlId, resultado.Valor!.UrlId);
        Assert.Equal("Alta", resultado.Valor.Nombre);
        Assert.Equal("Descripción", resultado.Valor.Descripción);
    }

    [Theory]
    [InlineData("Edit")]
    [InlineData("Deactivate")]
    [InlineData("Delete")]
    public async Task DefaultPriority_CuandoSeIntentaModificarEstadoOEliminar_Rechaza(string operación)
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        prioridadRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Prioridad { UrlId = urlId, Nombre = "Media", EstaActiva = true });
        var servicio = CrearServicio();

        if (operación == "Edit")
        {
            Result<PrioridadData> resultadoEdición = await servicio.UpdateAsync(
                urlId,
                new PrioridadParameters("Media urgente", null, 0),
                TestContext.Current.CancellationToken);

            Assert.False(resultadoEdición.EsExito);
            Assert.Equal(CodigosError.PrioridadMediaProtegida, resultadoEdición.Error);
        }
        else
        {
            Result resultado = operación == "Deactivate"
                ? await servicio.DeactivateAsync(urlId, TestContext.Current.CancellationToken)
                : await servicio.DeleteAsync(urlId, TestContext.Current.CancellationToken);

            Assert.False(resultado.EsExito);
            Assert.Equal(CodigosError.PrioridadMediaProtegida, resultado.Error);
        }

        await prioridadRepository.DidNotReceive().UpdateAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
        await prioridadRepository.DidNotReceive().DeleteAsync(urlId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ActivateAsync_CuandoPrioridadInactiva_LaActiva()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var prioridad = new Prioridad { UrlId = urlId, Nombre = "Alta", EstaActiva = false };
        prioridadRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(prioridad);

        Result resultado = await CrearServicio().ActivateAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.True(prioridad.EstaActiva);
        await prioridadRepository.Received(1).UpdateAsync(prioridad, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoPrioridadValida_ActualizaDatosNormalizados()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var prioridad = new Prioridad { UrlId = urlId, Nombre = "Antigua", EstaActiva = true };
        prioridadRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(prioridad);

        Result<PrioridadData> resultado = await CrearServicio().UpdateAsync(
            urlId,
            new PrioridadParameters(" Urgente ", "  Prioridad alta  ", 3),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal("Urgente", resultado.Valor!.Nombre);
        Assert.Equal("Prioridad alta", resultado.Valor.Descripción);
        Assert.Equal(3, resultado.Valor.Orden);
        await prioridadRepository.Received(1).UpdateAsync(prioridad, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNombreDuplicado_NoActualizaPrioridad()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        prioridadRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Prioridad { UrlId = urlId, Nombre = "Actual", EstaActiva = true });
        prioridadRepository.ExistsActiveNameAsync("URGENTE", urlId, Arg.Any<CancellationToken>()).Returns(true);

        Result<PrioridadData> resultado = await CrearServicio().UpdateAsync(
            urlId,
            new PrioridadParameters("Urgente", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PrioridadNombreDuplicado, resultado.Error);
        await prioridadRepository.DidNotReceive().UpdateAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoPrioridadNoExiste_DevuelveError()
    {
        Result<PrioridadData> resultado = await CrearServicio().UpdateAsync(
            System.Ulid.NewUlid(),
            new PrioridadParameters("Urgente", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.PrioridadAdministracionNoEncontrada, resultado.Error);
    }

    [Fact]
    public async Task ActivateAsync_CuandoNombreYaEstaActivo_DevuelveConflicto()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var prioridad = new Prioridad { UrlId = urlId, Nombre = "Alta", EstaActiva = false };
        prioridadRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(prioridad);
        prioridadRepository.ExistsActiveNameAsync("ALTA", urlId, Arg.Any<CancellationToken>()).Returns(true);

        Result resultado = await CrearServicio().ActivateAsync(urlId, TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.PrioridadNombreDuplicado, resultado.Error);
        Assert.False(prioridad.EstaActiva);
        await prioridadRepository.DidNotReceive().UpdateAsync(Arg.Any<Prioridad>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoPrioridadNoExiste_EsIdempotente()
    {
        Result resultado = await CrearServicio().DeleteAsync(
            System.Ulid.NewUlid(),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await prioridadRepository.DidNotReceive().DeleteAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    private PrioridadService CrearServicio()
    {
        return new PrioridadService(prioridadRepository);
    }
}
