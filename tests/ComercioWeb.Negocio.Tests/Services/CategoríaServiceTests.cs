using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class CategoríaServiceTests
{
    private readonly ICategoríaRepository categoríaRepository = Substitute.For<ICategoríaRepository>();

    [Fact]
    public async Task ValidateActiveAsync_CuandoCategoriaActiva_DevuelveExito()
    {
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Categoría { Id = 1, EstaActiva = true });
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.ValidateActiveAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
    }

    [Fact]
    public async Task ValidateActiveAsync_CuandoCategoriaInactiva_DevuelveError()
    {
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Categoría { Id = 1, EstaActiva = false });
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.ValidateActiveAsync(1, TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CategoriaInactiva, resultado.Error);
    }

    [Fact]
    public async Task DeactivateAsync_CuandoCategoriaActiva_DesactivaSinEliminar()
    {
        var categoría = new Categoría { Id = 1, EstaActiva = true };
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(categoría);
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.False(categoría.EstaActiva);
        await categoríaRepository.Received(1).UpdateAsync(categoría, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeactivateAsync_CuandoYaEstaInactiva_NoRepiteActualizacion()
    {
        var categoría = new Categoría { Id = 1, EstaActiva = false };
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(categoría);
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await categoríaRepository.DidNotReceive().UpdateAsync(Arg.Any<Categoría>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null, "CATEGORIA_NOMBRE_OBLIGATORIO")]
    [InlineData("   ", "CATEGORIA_NOMBRE_OBLIGATORIO")]
    public async Task CreateAsync_CuandoNombreFalta_DevuelveError(string? nombre, string error)
    {
        Result<CategoríaData> resultado = await CrearServicio().CreateAsync(
            new CategoríaParameters(nombre, null, 0),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(error, resultado.Error);
        await categoríaRepository.DidNotReceive().AddAsync(Arg.Any<Categoría>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoNombreSuperaLimite_DevuelveError()
    {
        Result<CategoríaData> resultado = await CrearServicio().CreateAsync(
            new CategoríaParameters(new string('A', 151), null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.CategoriaNombreLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateAsync_CuandoDescripcionSuperaLimite_DevuelveError()
    {
        Result<CategoríaData> resultado = await CrearServicio().CreateAsync(
            new CategoríaParameters("Soporte", new string('A', 4001), 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.CategoriaDescripcionLongitudInvalida, resultado.Error);
    }

    [Fact]
    public async Task CreateAsync_CuandoNombreDuplicadoIgnorandoCasing_DevuelveError()
    {
        categoríaRepository.ExistsActiveNameAsync("SOPORTE", null, Arg.Any<CancellationToken>()).Returns(true);

        Result<CategoríaData> resultado = await CrearServicio().CreateAsync(
            new CategoríaParameters(" soporte ", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.CategoriaNombreDuplicado, resultado.Error);
        await categoríaRepository.DidNotReceive().AddAsync(Arg.Any<Categoría>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPageAsync_CuandoConsultaPaginaValida_UsaDiezElementos()
    {
        PagedResult<CategoríaData> página = new([], 2, 10, 0);
        categoríaRepository.GetPageAsync(Arg.Any<CategoríasQuery>(), 10, Arg.Any<CancellationToken>())
            .Returns(página);

        Result<PagedResult<CategoríaData>> resultado = await CrearServicio().GetPageAsync(
            new CategoríasQuery(2),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(página, resultado.Valor);
    }

    [Fact]
    public async Task GetPageAsync_CuandoPaginaEsInvalida_NoConsultaRepositorio()
    {
        Result<PagedResult<CategoríaData>> resultado = await CrearServicio().GetPageAsync(
            new CategoríasQuery(0),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CategoriaOrdenInvalido, resultado.Error);
        await categoríaRepository.DidNotReceive().GetPageAsync(
            Arg.Any<CategoríasQuery>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoParametrosValidos_ActualizaCategoriaNormalizada()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var categoría = new Categoría { UrlId = urlId, Nombre = "Antigua", EstaActiva = true };
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(categoría);

        Result<CategoríaData> resultado = await CrearServicio().UpdateAsync(
            urlId,
            new CategoríaParameters(" Nueva ", "  Descripción  ", 4),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal("Nueva", resultado.Valor!.Nombre);
        Assert.Equal("Descripción", resultado.Valor.Descripción);
        Assert.Equal(4, resultado.Valor.Orden);
        await categoríaRepository.Received(1).ExistsActiveNameAsync(
            "NUEVA", urlId, Arg.Any<CancellationToken>());
        await categoríaRepository.Received(1).UpdateAsync(categoría, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoNombreDuplicado_NoActualizaCategoria()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Categoría { UrlId = urlId, Nombre = "Actual", EstaActiva = true });
        categoríaRepository.ExistsActiveNameAsync("OTRA", urlId, Arg.Any<CancellationToken>()).Returns(true);

        Result<CategoríaData> resultado = await CrearServicio().UpdateAsync(
            urlId,
            new CategoríaParameters("Otra", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.CategoriaNombreDuplicado, resultado.Error);
        await categoríaRepository.DidNotReceive().UpdateAsync(Arg.Any<Categoría>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CuandoCategoriaNoExiste_DevuelveError()
    {
        System.Ulid urlId = System.Ulid.NewUlid();

        Result<CategoríaData> resultado = await CrearServicio().UpdateAsync(
            urlId,
            new CategoríaParameters("Nueva", null, 0),
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.CategoriaAdministracionNoEncontrada, resultado.Error);
    }

    [Fact]
    public async Task ActivateAsync_CuandoCategoriaInactiva_LaActiva()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var categoría = new Categoría { UrlId = urlId, Nombre = "Soporte", EstaActiva = false };
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(categoría);

        Result resultado = await CrearServicio().ActivateAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.True(categoría.EstaActiva);
        await categoríaRepository.Received(1).UpdateAsync(categoría, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ActivateAsync_CuandoNombreYaEstaActivo_NoExisteConflictoConElMismoRegistro()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var categoría = new Categoría { UrlId = urlId, Nombre = "Soporte", EstaActiva = false };
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>()).Returns(categoría);
        categoríaRepository.ExistsActiveNameAsync("SOPORTE", urlId, Arg.Any<CancellationToken>()).Returns(false);

        Result resultado = await CrearServicio().ActivateAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.True(categoría.EstaActiva);
    }

    [Fact]
    public async Task DeleteAsync_CuandoCategoriaExiste_EliminaPorUrlId()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Categoría { UrlId = urlId });

        Result resultado = await CrearServicio().DeleteAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await categoríaRepository.Received(1).DeleteAsync(urlId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_CuandoCategoriaNoExiste_EsIdempotente()
    {
        Result resultado = await CrearServicio().DeleteAsync(
            System.Ulid.NewUlid(),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await categoríaRepository.DidNotReceive().DeleteAsync(Arg.Any<System.Ulid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeactivateAsync_CuandoCategoriaYaEstaInactiva_NoActualiza()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        categoríaRepository.GetByUrlIdAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(new Categoría { UrlId = urlId, EstaActiva = false });

        Result resultado = await CrearServicio().DeactivateAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await categoríaRepository.DidNotReceive().UpdateAsync(Arg.Any<Categoría>(), Arg.Any<CancellationToken>());
    }

    private CategoríaService CrearServicio()
    {
        return new CategoríaService(categoríaRepository);
    }
}
