using ComercioWeb.Entidades.Security;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using ComercioWeb.Web.ViewModels.Permisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Controllers;

public sealed class PermisosControllerTests
{
    [Fact]
    public void Controller_ExigeRolAdministradorYPermisoDeCreacion()
    {
        AuthorizeAttribute? authorization = typeof(PermisosController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault(atributo => atributo.Roles is not null);
        TienePermisoAttribute? permission = typeof(PermisosController)
            .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
            .Cast<TienePermisoAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorization);
        Assert.Equal("Administrador", authorization.Roles);
        Assert.NotNull(permission);
        Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);
    }

    [Fact]
    public async Task Index_CuandoLaConsultaEsExitosa_MapeaPermisosPorOrigen()
    {
        IPermissionService servicio = Substitute.For<IPermissionService>();
        System.Ulid urlId = System.Ulid.NewUlid();
        var usuario = new UserPermissionData(
            urlId,
            "usuario",
            "usuario@example.com",
            [new UserPermissionItem("Tickets.Ver", "Consultar tickets.", "Tickets", true, ["Agente"])]);
        var data = new PermissionAdministrationData(
            [new PermissionCatalogItem("Tickets.Ver", "Consultar tickets.", "Tickets")],
            [new RolePermissionData("Agente", [new PermissionCatalogItem("Tickets.Ver", "Consultar tickets.", "Tickets")])],
            usuario);
        servicio.GetAdministrationDataAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<PermissionAdministrationData>.Exito(data));
        var controller = new PermisosController(servicio);

        IActionResult resultado = await controller.Index(urlId, TestContext.Current.CancellationToken);

        PermisosViewModel modelo = Assert.IsType<PermisosViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Single(modelo.Permisos);
        Assert.Equal(urlId, modelo.UsuarioUrlId);
        PermisoUsuarioViewModel permiso = Assert.Single(Assert.IsType<UsuarioPermisosViewModel>(modelo.Usuario).Permisos);
        Assert.True(permiso.EsDirecto);
        Assert.Equal("Agente", Assert.Single(permiso.Roles));
        await servicio.Received(1).GetAdministrationDataAsync(urlId, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Index_CuandoUsuarioNoExiste_DevuelveNotFound()
    {
        IPermissionService servicio = Substitute.For<IPermissionService>();
        servicio.GetAdministrationDataAsync(Arg.Any<System.Ulid?>(), Arg.Any<CancellationToken>())
            .Returns(Result<PermissionAdministrationData>.Exito(new PermissionAdministrationData([], [], null)));
        var controller = new PermisosController(servicio);

        IActionResult resultado = await controller.Index(System.Ulid.NewUlid(), TestContext.Current.CancellationToken);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Index_SinUsuarioSeleccionado_MuestraCatalogoYRolesSinUsuario()
    {
        IPermissionService servicio = Substitute.For<IPermissionService>();
        servicio.GetAdministrationDataAsync(null, Arg.Any<CancellationToken>())
            .Returns(Result<PermissionAdministrationData>.Exito(new PermissionAdministrationData(
                [new PermissionCatalogItem("Tickets.Ver", "Consultar tickets.", "Tickets")],
                [new RolePermissionData("Agente", [])],
                null)));
        var controller = new PermisosController(servicio);

        IActionResult resultado = await controller.Index(null, TestContext.Current.CancellationToken);

        PermisosViewModel modelo = Assert.IsType<PermisosViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Single(modelo.Permisos);
        Assert.Equal("Agente", Assert.Single(modelo.Roles).Nombre);
        Assert.Null(modelo.Usuario);
    }

    [Fact]
    public async Task Index_CuandoServicioFalla_MuestraError()
    {
        IPermissionService servicio = Substitute.For<IPermissionService>();
        servicio.GetAdministrationDataAsync(Arg.Any<System.Ulid?>(), Arg.Any<CancellationToken>())
            .Returns(Result<PermissionAdministrationData>.Fallo("ERROR", "No fue posible consultar permisos."));
        var controller = new PermisosController(servicio);

        IActionResult resultado = await controller.Index(
            null,
            cancellationToken: TestContext.Current.CancellationToken);

        PermisosViewModel modelo = Assert.IsType<PermisosViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal("No fue posible consultar permisos.", modelo.Error);
        Assert.Empty(modelo.Permisos);
    }
}
