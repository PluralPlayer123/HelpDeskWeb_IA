using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class UsuariosControllerTests
{
    [Fact]
    public async Task Create_CuandoElServicioTieneExito_Redirecciona()
    {
        IUserAdministrationService service = Substitute.For<IUserAdministrationService>();
        service.CreateAsync(Arg.Any<CreateUserParameters>(), Arg.Any<CancellationToken>())
            .Returns(Result<UserAdministrationResult>.Exito(
                new UserAdministrationResult(42, "usuario@example.com", "Agente")));
        var controller = new UsuariosController(service);
        controller.TempData = Substitute.For<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionary>();

        IActionResult result = await controller.Create(
            new CreateUsuarioViewModel
            {
                Email = "usuario@example.com",
                Role = "Agente",
                TemporaryPassword = "InitialPassword1!"
            },
            TestContext.Current.CancellationToken);

        Assert.IsType<RedirectToActionResult>(result);
    }

    [Fact]
    public void Controller_ExigePermisoDeCreacionDeUsuarios()
    {
        TienePermisoAttribute? permission = typeof(UsuariosController)
            .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
            .Cast<TienePermisoAttribute>()
            .SingleOrDefault();

        Assert.NotNull(permission);
        Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);
        AuthorizeAttribute? authorization = typeof(UsuariosController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault(atributo => atributo.Roles is not null);
        Assert.NotNull(authorization);
        Assert.Equal("Administrador", authorization.Roles);
    }

    [Fact]
    public void CreateUsuarioViewModel_NoAceptaRolAdministrador()
    {
        var model = new CreateUsuarioViewModel
        {
            Email = "admin@example.com",
            Role = "Administrador",
            TemporaryPassword = "InitialPassword1!"
        };
        var context = new System.ComponentModel.DataAnnotations.ValidationContext(model);
        List<System.ComponentModel.DataAnnotations.ValidationResult> errors = [];

        bool valid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
            model,
            context,
            errors,
            validateAllProperties: true);

        Assert.False(valid);
    }
}
