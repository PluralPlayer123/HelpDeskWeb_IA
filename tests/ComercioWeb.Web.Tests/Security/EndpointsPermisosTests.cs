using ComercioWeb.Entidades.Security;
using ComercioWeb.Web.Controllers;
using ComercioWeb.Web.Security;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Web.Tests.Security;

public sealed class EndpointsPermisosTests
{
    [Fact]
    public void AccionesAdministrativas_ExigenAdministradorYPermisoYPostAntiforgery()
    {
        Type[] controladores =
        [
            typeof(CategoríasController),
            typeof(PrioridadesController),
            typeof(PermisosController),
            typeof(RolesController),
            typeof(UsuariosController)
        ];

        foreach (Type controlador in controladores)
        {
            AuthorizeAttribute? authorization = controlador
                .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                .Cast<AuthorizeAttribute>()
                .SingleOrDefault(atributo => atributo.Roles is not null);
            TienePermisoAttribute? permission = controlador
                .GetCustomAttributes(typeof(TienePermisoAttribute), inherit: true)
                .Cast<TienePermisoAttribute>()
                .SingleOrDefault();

            Assert.NotNull(authorization);
            Assert.Equal("Administrador", authorization.Roles);
            Assert.NotNull(permission);
            Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{Permisos.CrearUsuario}", permission.Policy);

            MethodInfo[] accionesPost = controlador.GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Where(metodo => metodo.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Length > 0)
                .ToArray();
            Assert.All(accionesPost, metodo => Assert.NotEmpty(
                metodo.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true)));
        }
    }

    [Fact]
    public void ControladoresAdministrativos_NoDependenDirectamenteDeDatos()
    {
        Type[] controladores =
        [
            typeof(CategoríasController),
            typeof(PrioridadesController),
            typeof(PermisosController),
            typeof(RolesController),
            typeof(UsuariosController)
        ];

        Assert.All(controladores, controlador => Assert.All(
            controlador.GetConstructors().SelectMany(ctor => ctor.GetParameters()),
            parametro => Assert.DoesNotContain("ComercioWeb.Datos", parametro.ParameterType.Namespace ?? string.Empty)));
    }

    [Fact]
    public void TicketsController_ProtegeCadaAccionConPermisoYRestringeEdicionYEliminacionAlAdministrador()
    {
        (string Action, string Permission, bool EsAdministrador, bool EsPost)[] acciones =
        [
            ("Index", Permisos.Tickets.Ver, false, false),
            ("Create", Permisos.Tickets.Crear, false, false),
            ("Create", Permisos.Tickets.Crear, false, true),
            ("Details", Permisos.Tickets.Detalle, false, false),
            ("CreateComment", Permisos.Tickets.Crear, false, true),
            ("DeleteComment", Permisos.Tickets.Eliminar, true, true),
            ("Edit", Permisos.Tickets.Editar, true, false),
            ("Edit", Permisos.Tickets.Editar, true, true),
            ("Delete", Permisos.Tickets.Eliminar, true, false),
            ("DeleteConfirmed", Permisos.Tickets.Eliminar, true, true)
        ];

        foreach ((string action, string permission, bool esAdministrador, bool esPost) in acciones)
        {
            MethodInfo método = typeof(TicketsController).GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Single(item => item.Name == action &&
                    (esPost == item.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Length > 0));
            TienePermisoAttribute atributoPermiso = método.GetCustomAttribute<TienePermisoAttribute>()!;

            Assert.NotNull(atributoPermiso);
            Assert.Equal($"{TienePermisoAttribute.PolicyPrefix}{permission}", atributoPermiso.Policy);
            Assert.Equal(esAdministrador,
                método.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                    .Cast<AuthorizeAttribute>()
                    .Any(atributo => atributo.Roles == TicketAuthorization.AdministratorRole));
            if (esPost)
            {
                Assert.NotEmpty(método.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true));
            }
        }
    }

    [Fact]
    public void EnsureValid_CuandoTodasLasAccionesTienenMetadata_NoFalla()
    {
        var descriptor = new ControllerActionDescriptor
        {
            ControllerName = "Cuenta",
            ActionName = "Login",
            MethodInfo = typeof(EndpointsPermisosTests).GetMethod(nameof(TestAction), BindingFlags.NonPublic | BindingFlags.Static)!,
            ControllerTypeInfo = typeof(EndpointsPermisosTests).GetTypeInfo(),
            EndpointMetadata = [new AllowAnonymousAttribute()]
        };
        IActionDescriptorCollectionProvider provider = CrearProvider(descriptor);
        var verifier = new EndpointPermissionVerifier(provider);

        verifier.EnsureValid();
    }

    [Fact]
    public void GetInvalidEndpoints_CuandoFaltaMetadata_DevuelveLaAccion()
    {
        var descriptor = new ControllerActionDescriptor
        {
            ControllerName = "Home",
            ActionName = "Index",
            MethodInfo = typeof(EndpointsPermisosTests).GetMethod(nameof(TestAction), BindingFlags.NonPublic | BindingFlags.Static)!,
            ControllerTypeInfo = typeof(EndpointsPermisosTests).GetTypeInfo(),
            EndpointMetadata = []
        };
        IActionDescriptorCollectionProvider provider = CrearProvider(descriptor);
        var verifier = new EndpointPermissionVerifier(provider);

        IReadOnlyCollection<string> invalidEndpoints = verifier.GetInvalidEndpoints();

        Assert.Equal(["Home.Index"], invalidEndpoints);
    }

    private static IActionDescriptorCollectionProvider CrearProvider(ControllerActionDescriptor descriptor)
    {
        IActionDescriptorCollectionProvider provider = Substitute.For<IActionDescriptorCollectionProvider>();
        provider.ActionDescriptors.Returns(new ActionDescriptorCollection([descriptor], version: 1));
        return provider;
    }

    private static void TestAction()
    {
    }
}
