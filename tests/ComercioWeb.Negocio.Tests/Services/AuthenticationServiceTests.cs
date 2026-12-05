using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Negocio.Services;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class AuthenticationServiceTests
{
    [Fact]
    public async Task SignInAsync_CuandoCredencialesValidas_UsaEmailNormalizadoYRecordarme()
    {
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAuthenticationProvider authenticationProvider = Substitute.For<IAuthenticationProvider>();
        var usuario = new Usuario { Id = 42, Email = "usuario@example.com" };
        accountRepository.GetByEmailAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(usuario);
        authenticationProvider.SignInAsync(usuario, "Password1!", true, Arg.Any<CancellationToken>())
            .Returns(new AuthenticationResult(true, null, "Autenticado", DebeCambiarContraseña: true));
        var service = new AuthenticationService(accountRepository, authenticationProvider);

        var resultado = await service.SignInAsync(
            new SignInParameters(" usuario@example.com ", "Password1!", true),
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.True(resultado.Valor?.DebeCambiarContraseña);
        await authenticationProvider.Received(1).SignInAsync(
            usuario,
            "Password1!",
            true,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SignInAsync_CuandoUsuarioNoExiste_DevuelveCredencialesInvalidas()
    {
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAuthenticationProvider authenticationProvider = Substitute.For<IAuthenticationProvider>();
        accountRepository.GetByEmailAsync("ausente@example.com", Arg.Any<CancellationToken>()).Returns((Usuario?)null);
        var service = new AuthenticationService(accountRepository, authenticationProvider);

        var resultado = await service.SignInAsync(
            new SignInParameters("ausente@example.com", "Password1!", false),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CredencialesInvalidas, resultado.Error);
        await authenticationProvider.DidNotReceive().SignInAsync(
            Arg.Any<Usuario>(),
            Arg.Any<string>(),
            Arg.Any<bool>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SignInAsync_CuandoProveedorIndicaBloqueo_PropagaError()
    {
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAuthenticationProvider authenticationProvider = Substitute.For<IAuthenticationProvider>();
        var usuario = new Usuario { Id = 42, Email = "usuario@example.com" };
        accountRepository.GetByEmailAsync("usuario@example.com", Arg.Any<CancellationToken>()).Returns(usuario);
        authenticationProvider.SignInAsync(usuario, "Password1!", false, Arg.Any<CancellationToken>())
            .Returns(new AuthenticationResult(false, CodigosError.CuentaBloqueada, "Bloqueada", EstaBloqueado: true));
        var service = new AuthenticationService(accountRepository, authenticationProvider);

        var resultado = await service.SignInAsync(
            new SignInParameters("usuario@example.com", "Password1!", false),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CuentaBloqueada, resultado.Error);
    }

    [Theory]
    [InlineData(null, "Password1!")]
    [InlineData("usuario@example.com", " ")]
    public async Task SignInAsync_CuandoFaltanCredenciales_NoConsultaRepositorio(string? email, string? password)
    {
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAuthenticationProvider authenticationProvider = Substitute.For<IAuthenticationProvider>();
        var service = new AuthenticationService(accountRepository, authenticationProvider);

        var resultado = await service.SignInAsync(
            new SignInParameters(email, password, false),
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.CredencialesInvalidas, resultado.Error);
        await accountRepository.DidNotReceive().GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}