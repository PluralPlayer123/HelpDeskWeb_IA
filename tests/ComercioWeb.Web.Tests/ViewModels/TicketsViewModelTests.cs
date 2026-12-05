using System.ComponentModel.DataAnnotations;
using ComercioWeb.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Mvc.Rendering;
using Xunit;

namespace ComercioWeb.Web.Tests.ViewModels;

public sealed class TicketsViewModelTests
{
    [Fact]
    public void CrearTicketViewModel_ValidaLimitesYRequerimientoDelTitulo()
    {
        Assert.False(EsValido(new CrearTicketViewModel { Titulo = null }));
        Assert.False(EsValido(new CrearTicketViewModel { Titulo = new string('A', 151) }));
        Assert.False(EsValido(new CrearTicketViewModel { Titulo = "Título", Descripcion = new string('A', 4001) }));
        Assert.True(EsValido(new CrearTicketViewModel { Titulo = new string('A', 150), Descripcion = new string('A', 4000) }));
    }

    [Fact]
    public void CrearTicketViewModel_UsaListasDeSeleccionYNadaPermiteEditarElCreador()
    {
        var model = new CrearTicketViewModel
        {
            Titulo = "Título",
            Categorias = [new SelectListItem("Categoría", "1")],
            Prioridades = [new SelectListItem("Media", "2")],
            Destinatarios = [new SelectListItem("Agente", "3")]
        };

        Assert.Single(model.Categorias);
        Assert.Single(model.Prioridades);
        Assert.Single(model.Destinatarios);
        Assert.DoesNotContain(typeof(CrearTicketViewModel).GetProperties(), propiedad =>
            propiedad.Name.Contains("Solicitante", StringComparison.Ordinal)
            || propiedad.Name.Contains("Creador", StringComparison.Ordinal));
    }

    [Fact]
    public void EditarTicketViewModel_ValidaLimitesYConservaListasDeSeleccion()
    {
        var model = new EditarTicketViewModel
        {
            Titulo = new string('A', 151),
            Categorias = [new SelectListItem("Categoría", "1")],
            Prioridades = [new SelectListItem("Alta", "2")],
            Destinatarios = [new SelectListItem("Administrador", "3")]
        };

        Assert.False(EsValido(model));
        Assert.Single(model.Categorias);
        Assert.Single(model.Prioridades);
        Assert.Single(model.Destinatarios);
        Assert.Null(model.AgenteAsignadoUrlId);
    }

    [Fact]
    public void ViewModelsDeConsulta_ExponenSoloDatosDePresentacion()
    {
        Assert.DoesNotContain(typeof(TicketListItemViewModel).GetProperties(), propiedad =>
            propiedad.Name.EndsWith("Id", StringComparison.Ordinal) && propiedad.Name != "UrlId");
        Assert.DoesNotContain(typeof(TicketDetailsViewModel).GetProperties(), propiedad =>
            propiedad.Name.EndsWith("Id", StringComparison.Ordinal) && propiedad.Name != "UrlId");
    }

    private static bool EsValido(object model)
    {
        return Validator.TryValidateObject(model, new ValidationContext(model), [], validateAllProperties: true);
    }
}
