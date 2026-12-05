using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class PermissionServiceTests
{
    [Fact]
    public async Task GetAdministrationDataAsync_DelegatesUrlIdAndCancellationToken()
    {
        IPermissionRepository repository = Substitute.For<IPermissionRepository>();
        System.Ulid urlId = System.Ulid.NewUlid();
        var data = new ComercioWeb.Negocio.Interfaces.Services.PermissionAdministrationData([], [], null);
        repository.GetAdministrationDataAsync(urlId, Arg.Any<CancellationToken>()).Returns(data);
        var service = new PermissionService(repository);

        var resultado = await service.GetAdministrationDataAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Same(data, resultado.Valor);
        await repository.Received(1).GetAdministrationDataAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetPermissionsAsync_CuandoUsuarioIdNoValido_DevuelveColeccionVacia()
    {
        IPermissionRepository repository = Substitute.For<IPermissionRepository>();
        var service = new PermissionService(repository);

        var resultado = await service.GetPermissionsAsync(0, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Empty(resultado.Valor!);
        await repository.DidNotReceive().GetPermissionsAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HasPermissionAsync_CuandoPermisoEstaAsignado_DevuelveTrue()
    {
        IPermissionRepository repository = Substitute.For<IPermissionRepository>();
        repository.GetPermissionsAsync(42, Arg.Any<CancellationToken>()).Returns(["Cuenta.IniciarSesion"]);
        var service = new PermissionService(repository);

        var resultado = await service.HasPermissionAsync(
            42,
            "Cuenta.IniciarSesion",
            TestContext.Current.CancellationToken);

        Assert.True(resultado.Valor);
    }

    [Fact]
    public async Task HasPermissionAsync_CuandoPermisoNoCoincideExactamente_DevuelveFalse()
    {
        IPermissionRepository repository = Substitute.For<IPermissionRepository>();
        repository.GetPermissionsAsync(42, Arg.Any<CancellationToken>()).Returns(["Cuenta.IniciarSesion"]);
        var service = new PermissionService(repository);

        var resultado = await service.HasPermissionAsync(
            42,
            "cuenta.iniciarsesion",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.Valor);
    }

    [Fact]
    public async Task EnsureAuthorizationDataAsync_ProyectaLosConteosDelRepositorio()
    {
        IPermissionRepository repository = Substitute.For<IPermissionRepository>();
        repository.EnsureAuthorizationDataAsync(Arg.Any<IReadOnlyCollection<PermissionSeedItem>>(), Arg.Any<CancellationToken>())
            .Returns(new PermissionRepositorySeedResult(3, 6, 13));
        var service = new PermissionService(repository);

        var resultado = await service.EnsureAuthorizationDataAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new ComercioWeb.Negocio.Interfaces.Services.PermissionSeedResult(3, 6, 13), resultado.Valor);
        await repository.Received(1).EnsureAuthorizationDataAsync(
            Arg.Is<IReadOnlyCollection<PermissionSeedItem>>(items => items.Count >= 5),
            Arg.Any<CancellationToken>());
    }
}