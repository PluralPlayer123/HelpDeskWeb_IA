using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class AccountServiceTests
{
    [Fact]
    public async Task RegisterAsync_CuandoDatosValidos_CreaSolicitanteConEmailNormalizado()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        repository.IsEmailRegisteredAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(false);
        repository.CreateSolicitanteAsync("usuario@example.com", "Password1!", Arg.Any<CancellationToken>())
            .Returns(new AccountOperationResult(true, null, "Creada", new Usuario { Id = 42 }));
        var service = new AccountService(repository);

        var resultado = await service.RegisterAsync(
            new RegisterAccountParameters(" usuario@example.com ", "Password1!"),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal("usuario@example.com", resultado.Valor?.Email);
        await repository.Received(1).CreateSolicitanteAsync(
            "usuario@example.com",
            "Password1!",
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("correo-invalido", "Password1!")]
    [InlineData("usuario@example.com", " ")]
    public async Task RegisterAsync_CuandoDatosNoSonValidos_RechazaSinConsultarRepositorio(
        string email,
        string password)
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var service = new AccountService(repository);

        var resultado = await service.RegisterAsync(
            new RegisterAccountParameters(email, password),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        await repository.DidNotReceive().IsEmailRegisteredAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_CuandoEmailYaRegistrado_RechazaSinCrear()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        repository.IsEmailRegisteredAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(true);
        var service = new AccountService(repository);

        var resultado = await service.RegisterAsync(
            new RegisterAccountParameters("usuario@example.com", "Password1!"),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.EmailYaRegistrado, resultado.Error);
        await repository.DidNotReceive().CreateSolicitanteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangePasswordAsync_CuandoUsuarioNoExiste_DevuelveError()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var service = new AccountService(repository);

        var resultado = await service.ChangePasswordAsync(
            new ChangePasswordParameters(42, "Current1!", "Changed2!"),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.UsuarioNoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task ChangePasswordAsync_CuandoUsuarioExiste_ActualizaPassword()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var usuario = new Usuario { Id = 42 };
        repository.GetByIdAsync(42, Arg.Any<CancellationToken>()).Returns(usuario);
        repository.UpdatePasswordAsync(usuario, "Current1!", "Changed2!", Arg.Any<CancellationToken>())
            .Returns(new AccountOperationResult(true, null, "Actualizada"));
        var service = new AccountService(repository);

        var resultado = await service.ChangePasswordAsync(
            new ChangePasswordParameters(42, "Current1!", "Changed2!"),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await repository.Received(1).UpdatePasswordAsync(
            usuario,
            "Current1!",
            "Changed2!",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RequestPasswordResetAsync_CuandoEmailValido_DevuelveTokenGenerado()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var usuario = new Usuario { Id = 42, Email = "usuario@example.com" };
        repository.GetByEmailAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(usuario);
        repository.GeneratePasswordResetTokenAsync(usuario, Arg.Any<CancellationToken>()).Returns("test-token");
        var service = new AccountService(repository);

        var resultado = await service.RequestPasswordResetAsync(
            " usuario@example.com ",
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal("test-token", resultado.Valor?.Token);
    }

    [Fact]
    public async Task RequestPasswordResetAsync_CuandoEmailInvalido_NoConsultaRepositorio()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var service = new AccountService(repository);

        var resultado = await service.RequestPasswordResetAsync(
            "correo-invalido",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.EmailInvalido, resultado.Error);
        await repository.DidNotReceive().GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RequestPasswordResetAsync_CuandoUsuarioNoExiste_DevuelveError()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        repository.GetByEmailAsync("ausente@example.com", Arg.Any<CancellationToken>()).Returns((Usuario?)null);
        var service = new AccountService(repository);

        var resultado = await service.RequestPasswordResetAsync(
            "ausente@example.com",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.UsuarioNoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task ResetPasswordAsync_CuandoTokenValido_DelegaaRepositorio()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var usuario = new Usuario { Id = 42, Email = "usuario@example.com" };
        repository.GetByEmailAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(usuario);
        repository.ResetPasswordAsync(usuario, "test-token", "Changed2!", Arg.Any<CancellationToken>())
            .Returns(new AccountOperationResult(true, null, "Restablecida"));
        var service = new AccountService(repository);

        var resultado = await service.ResetPasswordAsync(
            new ResetPasswordParameters("usuario@example.com", "test-token", "Changed2!"),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await repository.Received(1).ResetPasswordAsync(
            usuario,
            "test-token",
            "Changed2!",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ResetPasswordAsync_CuandoTokenFalta_RechazaSinConsultarRepositorio()
    {
        IAccountRepository repository = Substitute.For<IAccountRepository>();
        var service = new AccountService(repository);

        var resultado = await service.ResetPasswordAsync(
            new ResetPasswordParameters("usuario@example.com", " ", "Changed2!"),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.TokenInvalido, resultado.Error);
        await repository.DidNotReceive().GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}