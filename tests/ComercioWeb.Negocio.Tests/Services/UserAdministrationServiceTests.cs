using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class UserAdministrationServiceTests
{
    [Theory]
    [InlineData("Solicitante")]
    [InlineData("Agente")]
    [InlineData("Administrador")]
    public async Task SetUserRoleAsync_CuandoRolExistente_DelegaOperacion(string rol)
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        System.Ulid urlId = System.Ulid.NewUlid();
        var operation = new ComercioWeb.Negocio.Interfaces.Services.UserRoleOperation(urlId, rol, true);
        repository.SetUserRoleAsync(operation, Arg.Any<CancellationToken>())
            .Returns(new ComercioWeb.Negocio.Interfaces.Services.UserRoleOperationResult(true, null, "Rol asignado."));
        var service = new UserAdministrationService(repository);

        Result result = await service.SetUserRoleAsync(operation, TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        await repository.Received(1).SetUserRoleAsync(operation, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SetUserRoleAsync_CuandoRolNoPermitido_NoLlamaRepositorio()
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        var service = new UserAdministrationService(repository);

        Result result = await service.SetUserRoleAsync(
            new ComercioWeb.Negocio.Interfaces.Services.UserRoleOperation(System.Ulid.NewUlid(), "Otro", true),
            TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal(ComercioWeb.Negocio.Common.CodigosError.RolAdministracionNoPermitido, result.Error);
        await repository.DidNotReceive().SetUserRoleAsync(
            Arg.Any<ComercioWeb.Negocio.Interfaces.Services.UserRoleOperation>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetUsersPageAsync_RecortaBusquedaYSolicitaDiezResultados()
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        var page = new ComercioWeb.Negocio.Common.PagedResult<
            ComercioWeb.Negocio.Interfaces.Services.AdministrationUserData>([], 2, 10, 0);
        repository.GetUsersPageAsync(Arg.Any<ComercioWeb.Negocio.Interfaces.Services.UsersAdministrationQuery>(), 10,
                Arg.Any<CancellationToken>())
            .Returns(page);
        var service = new UserAdministrationService(repository);

        Result<ComercioWeb.Negocio.Common.PagedResult<
            ComercioWeb.Negocio.Interfaces.Services.AdministrationUserData>> result =
            await service.GetUsersPageAsync(
                new ComercioWeb.Negocio.Interfaces.Services.UsersAdministrationQuery(2, "  admin@example.com  "),
                TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        Assert.Same(page, result.Valor);
        await repository.Received(1).GetUsersPageAsync(
            new ComercioWeb.Negocio.Interfaces.Services.UsersAdministrationQuery(2, "admin@example.com"),
            10,
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task GetUsersPageAsync_CuandoPaginaEsInvalida_NoConsultaRepositorio()
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        var service = new UserAdministrationService(repository);

        Result<ComercioWeb.Negocio.Common.PagedResult<
            ComercioWeb.Negocio.Interfaces.Services.AdministrationUserData>> result =
            await service.GetUsersPageAsync(
                new ComercioWeb.Negocio.Interfaces.Services.UsersAdministrationQuery(0),
                TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal(ComercioWeb.Negocio.Common.CodigosError.PaginaInvalida, result.Error);
        await repository.DidNotReceive().GetUsersPageAsync(
            Arg.Any<ComercioWeb.Negocio.Interfaces.Services.UsersAdministrationQuery>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("Solicitante")]
    [InlineData("Agente")]
    public async Task CreateAsync_CuandoElRolEstaPermitido_CreaUsuario(string role)
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        repository.IsEmailRegisteredAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(false);
        repository.CreateAsync("usuario@example.com", "InitialPassword1!", role, Arg.Any<CancellationToken>())
            .Returns(new UserAdministrationOperationResult(
                true,
                null,
                "Cuenta creada.",
                new ComercioWeb.Entidades.Usuario { Id = 42 }));
        var service = new UserAdministrationService(repository);

        Result<ComercioWeb.Negocio.Interfaces.Services.UserAdministrationResult> result =
            await service.CreateAsync(
                new ComercioWeb.Negocio.Interfaces.Services.CreateUserParameters(
                    " usuario@example.com ",
                    role,
                    "InitialPassword1!"),
                TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        Assert.Equal(role, result.Valor?.Role);
        await repository.Received(1).CreateAsync(
            "usuario@example.com",
            "InitialPassword1!",
            role,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_CuandoRolAdministrador_EsRechazadoSinCrear()
    {
        IUserAdministrationRepository repository = Substitute.For<IUserAdministrationRepository>();
        var service = new UserAdministrationService(repository);

        Result<ComercioWeb.Negocio.Interfaces.Services.UserAdministrationResult> result =
            await service.CreateAsync(
                new ComercioWeb.Negocio.Interfaces.Services.CreateUserParameters(
                    "admin@example.com",
                    "Administrador",
                    "InitialPassword1!"),
                TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal(CodigosError.RolNoPermitido, result.Error);
        await repository.DidNotReceive().CreateAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }
}
