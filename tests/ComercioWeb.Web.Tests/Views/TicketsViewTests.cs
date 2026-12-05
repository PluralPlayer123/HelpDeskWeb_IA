using Xunit;

namespace ComercioWeb.Web.Tests.Views;

public sealed class TicketsViewTests
{
    [Fact]
    public void Layout_MuestraMenuTicketsYEnlacesSegunPermisos()
    {
        string vista = LeerVista("Shared", "_Layout.cshtml");

        Assert.Contains("asp-controller=\"Tickets\" asp-action=\"Index\"", vista);
        Assert.Contains("asp-controller=\"Tickets\" asp-action=\"Create\"", vista);
        Assert.Contains("Tickets.Ver", vista);
        Assert.Contains("Tickets.Crear", vista);
    }

    [Fact]
    public void Create_MuestraCamposYValidacionDelFormulario()
    {
        string vista = LeerVista("Tickets", "Create.cshtml");

        Assert.Contains("asp-for=\"Titulo\"", vista);
        Assert.Contains("asp-for=\"Descripcion\"", vista);
        Assert.Contains("asp-for=\"CategoriaUrlId\"", vista);
        Assert.Contains("asp-for=\"PrioridadUrlId\"", vista);
        Assert.Contains("asp-for=\"AgenteAsignadoUrlId\"", vista);
        Assert.Contains("asp-validation-summary=\"ModelOnly\"", vista);
        Assert.Contains("asp-validation-for=\"Titulo\"", vista);
        Assert.Contains("method=\"post\"", vista);
    }

    [Fact]
    public void IndexYDetails_RestringenAccionesAdministrativasYUsanUrlId()
    {
        string listado = LeerVista("Tickets", "Index.cshtml");
        string detalle = LeerVista("Tickets", "Details.cshtml");

        Assert.Contains("User.IsInRole(\"Administrador\")", listado);
        Assert.Contains("asp-action=\"Edit\" asp-route-urlId=\"@ticket.UrlId\"", listado);
        Assert.Contains("asp-action=\"Delete\" asp-route-urlId=\"@ticket.UrlId\"", listado);
        Assert.Contains("User.IsInRole(\"Administrador\")", detalle);
        Assert.Contains("asp-route-urlId=\"@Model.UrlId\"", detalle);
    }

    [Fact]
    public void Details_MuestraHistorialPaginadoYFormulariosProtegidos()
    {
        string vista = LeerVista("Tickets", "Details.cshtml");

        Assert.Contains("@comentario.Contenido", vista);
        Assert.Contains("@comentario.NombreUsuario", vista);
        Assert.Contains("asp-route-pageNumber", vista);
        Assert.Contains("asp-action=\"CreateComment\"", vista);
        Assert.Contains("asp-for=\"NuevoComentario.Contenido\"", vista);
        Assert.Contains("asp-validation-for=\"NuevoComentario.Contenido\"", vista);
        Assert.Contains("asp-action=\"DeleteComment\"", vista);
        Assert.Contains("User.HasClaim(\"permiso\", Permisos.Tickets.Crear)", vista);
        Assert.Contains("Model.Estado is \"Abierto\" or \"EnProgreso\"", vista);
        Assert.Contains("User.IsInRole(\"Administrador\")", vista);
        Assert.Contains("Permisos.Tickets.Eliminar", vista);
        Assert.DoesNotContain("@comentario.Fecha", vista);
        Assert.DoesNotContain("asp-action=\"EditComment\"", vista);
        Assert.DoesNotContain("name=\"id\"", vista);
    }

    private static string LeerVista(params string[] partesRuta)
    {
        DirectoryInfo? directorio = new(AppContext.BaseDirectory);
        while (directorio is not null)
        {
            string rutaVista = Path.Combine([directorio.FullName, "src", "ComercioWeb.Web", "Views", .. partesRuta]);
            if (File.Exists(rutaVista))
            {
                return File.ReadAllText(rutaVista);
            }

            directorio = directorio.Parent;
        }

        throw new DirectoryNotFoundException($"No se encontró la vista {string.Join(Path.DirectorySeparatorChar, partesRuta)}.");
    }
}
