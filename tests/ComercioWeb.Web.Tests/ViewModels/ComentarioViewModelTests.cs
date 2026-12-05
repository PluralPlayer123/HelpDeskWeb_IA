using System.ComponentModel.DataAnnotations;
using ComercioWeb.Web.ViewModels.Tickets;
using Xunit;

namespace ComercioWeb.Web.Tests.ViewModels;

public sealed class ComentarioViewModelTests
{
    [Fact]
    public void ComentarioViewModel_ExponeSoloUrlIdContenidoYAutor()
    {
        string[] nombresPropiedades = typeof(ComentarioViewModel).GetProperties()
            .Select(propiedad => propiedad.Name)
            .Order()
            .ToArray();

        Assert.Equal(new[] { "Contenido", "NombreUsuario", "UrlId" }, nombresPropiedades);
    }

    [Fact]
    public void CrearComentarioViewModel_ValidaContenidoObligatorioYLimite()
    {
        Assert.False(EsValido(new CrearComentarioViewModel { Contenido = null }));
        Assert.False(EsValido(new CrearComentarioViewModel { Contenido = string.Empty }));
        Assert.False(EsValido(new CrearComentarioViewModel { Contenido = new string('A', 501) }));
        Assert.True(EsValido(new CrearComentarioViewModel { Contenido = new string('A', 500) }));
    }

    private static bool EsValido(object model)
    {
        return Validator.TryValidateObject(model, new ValidationContext(model), [], validateAllProperties: true);
    }
}
