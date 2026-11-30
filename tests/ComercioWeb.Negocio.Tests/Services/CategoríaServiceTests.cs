using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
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
    public async Task DeactivateAsync_CuandoCategoriaActiva_DesactivaYEliminaLogicamente()
    {
        var categoría = new Categoría { Id = 1, EstaActiva = true };
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(categoría);
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.False(categoría.EstaActiva);
        await categoríaRepository.Received(1).DeleteAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeactivateAsync_CuandoYaEstaInactiva_NoRepiteEliminacion()
    {
        var categoría = new Categoría { Id = 1, EstaActiva = false };
        categoríaRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(categoría);
        var servicio = new CategoríaService(categoríaRepository);

        Result resultado = await servicio.DeactivateAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await categoríaRepository.DidNotReceive().DeleteAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
