using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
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
}
