using ComercioWeb.Entidades.Enums;
using ComercioWeb.Negocio.Interfaces.Services;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Services;

public sealed class ComentarioContractsTests
{
    [Fact]
    public void ComentarioData_CuandoSeConstruye_ConservaUrlIdContenidoYAutor()
    {
        System.Ulid urlId = System.Ulid.NewUlid();
        var dato = new ComentarioData(urlId, "No puedo acceder", "solicitante");

        Assert.Equal(urlId, dato.UrlId);
        Assert.Equal("No puedo acceder", dato.Contenido);
        Assert.Equal("solicitante", dato.NombreUsuario);
    }

    [Fact]
    public void ComentarioQuery_CuandoNoSeIndicaPagina_UsaLaPrimeraPagina()
    {
        var consulta = new ComentarioQuery();

        Assert.Equal(1, consulta.PageNumber);
    }

    [Fact]
    public void ComentarioCreationParameters_CuandoSeConstruye_ConservaLaIdentidadAutenticada()
    {
        System.Ulid ticketUrlId = System.Ulid.NewUlid();
        var parametros = new ComentarioCreationParameters(ticketUrlId, "Comentario", 42, true);

        Assert.Equal(ticketUrlId, parametros.TicketUrlId);
        Assert.Equal("Comentario", parametros.Contenido);
        Assert.Equal(42, parametros.UsuarioId);
        Assert.True(parametros.EsAdministrador);
    }

    [Fact]
    public void ComentarioTicketData_CuandoSeConstruye_ConservaElContextoMinimoDelTicket()
    {
        var dato = new ComentarioTicketData(12, 42, EstadoTicket.EnProgreso);

        Assert.Equal(12, dato.TicketId);
        Assert.Equal(42, dato.SolicitanteId);
        Assert.Equal(EstadoTicket.EnProgreso, dato.Estado);
    }
}
