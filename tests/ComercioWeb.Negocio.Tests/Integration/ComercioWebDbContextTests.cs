using ComercioWeb.Datos.Context;
using ComercioWeb.Datos.Interceptors;
using ComercioWeb.Datos.Repositories;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace ComercioWeb.Negocio.Tests.Integration;

public sealed class ComercioWebDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_CuandoGuardaTicket_AplicaAuditoriaYRelaciones()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var categoría = new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Soporte",
            EstaActiva = true
        };
        var prioridad = new Prioridad
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Urgente",
            EstaActiva = true,
            Orden = 5
        };
        var solicitante = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "solicitante"
        };
        var agente = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "agente"
        };
        context.AddRange(categoría, prioridad, solicitante, agente);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Problema de acceso",
            CategoriaId = categoría.Id,
            PrioridadId = prioridad.Id,
            SolicitanteId = solicitante.Id,
            AgenteAsignadoId = agente.Id
        };
        context.Tickets.Add(ticket);
        DateTime antes = DateTime.UtcNow;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        DateTime después = DateTime.UtcNow;

        Assert.InRange(ticket.FechaCreacion, antes, después);
        Assert.InRange(ticket.FechaModificacion, antes, después);
        Assert.False(ticket.EstaEliminado);
        Assert.Equal(26, ticket.UrlId.ToString().Length);
        Assert.Equal(agente.Id, ticket.AgenteAsignadoId);
    }

    [Fact]
    public async Task Database_CuandoEliminaCatalogosReferenciados_ConservaTicketConReferenciasNulas()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Categoría categoría, Prioridad prioridad) = await CrearTicketConCatalogosAsync(context);

        await context.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM [Categorías] WHERE [Id] = {categoría.Id}",
            TestContext.Current.CancellationToken);
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM [Prioridades] WHERE [Id] = {prioridad.Id}",
            TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Ticket? conservado = await context.Tickets.SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);

        Assert.NotNull(conservado);
        Assert.Null(conservado!.CategoriaId);
        Assert.Null(conservado.PrioridadId);
    }

    [Fact]
    public async Task Database_CuandoCambiaCasingDelNombreActivo_RechazaDuplicadoPeroPermiteInactivo()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var categoría = CrearCategoria("Soporte");
        context.Categorías.Add(categoría);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categorías.Add(CrearCategoria("SOPORTE"));

        await Assert.ThrowsAsync<DbUpdateException>(
            async () => await context.SaveChangesAsync(TestContext.Current.CancellationToken));
        context.ChangeTracker.Clear();
        categoría = await context.Categorías.SingleAsync(
            item => item.Nombre == "Soporte",
            TestContext.Current.CancellationToken);
        categoría.EstaActiva = false;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categorías.Add(CrearCategoria("SOPORTE"));

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(2, await context.Categorías.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CategoríaRepository_CuandoPaginaLista_DevuelveDiezElementosConOrdenEstable()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        for (int indice = 1; indice <= 12; indice++)
        {
            context.Categorías.Add(CrearCategoria($"Categoría {indice:00}", indice));
        }

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        ICategoríaRepository repository = new CategoríaRepository(context);

        var página = await repository.GetPageAsync(
            new CategoríasQuery(2),
            10,
            TestContext.Current.CancellationToken);

        Assert.Equal(12, página.TotalCount);
        Assert.Equal(2, página.Items.Count);
        Assert.Equal(["Categoría 11", "Categoría 12"], página.Items.Select(item => item.Nombre));
    }

    [Fact]
    public async Task CategoríaRepository_CuandoBuscaYFiltraPorEstado_DevuelveCoincidencias()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Categoría categoríaActiva = CrearCategoria("Soporte técnico");
        Categoría categoríaInactiva = CrearCategoria("Soporte general");
        categoríaInactiva.EstaActiva = false;
        context.Categorías.AddRange(categoríaActiva, categoríaInactiva, CrearCategoria("Ventas"));
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        ICategoríaRepository repository = new CategoríaRepository(context);

        PagedResult<CategoríaData> página = await repository.GetPageAsync(
            new CategoríasQuery(1, " SOPORTE ", false),
            10,
            TestContext.Current.CancellationToken);

        CategoríaData resultado = Assert.Single(página.Items);
        Assert.Equal(categoríaInactiva.UrlId, resultado.UrlId);
        Assert.False(resultado.EstaActiva);
        Assert.Equal(1, página.TotalCount);
    }

    [Fact]
    public async Task CategoríaRepository_CuandoConsultaActivas_ExcluyeInactivasYOrdena()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Categoría segunda = CrearCategoria("Categoría activa segunda", 2);
        Categoría primera = CrearCategoria("Categoría activa primera", 1);
        Categoría inactiva = CrearCategoria("Categoría inactiva", 0);
        Categoría eliminada = CrearCategoria("Categoría eliminada", 3);
        inactiva.EstaActiva = false;
        context.Categorías.AddRange(segunda, inactiva, primera, eliminada);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categorías.Remove(eliminada);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        IReadOnlyCollection<CategoríaData> activas = await new CategoríaRepository(context)
            .GetActiveAsync(TestContext.Current.CancellationToken);

        Assert.Equal([primera.UrlId, segunda.UrlId], activas.Select(categoría => categoría.UrlId));
        Assert.DoesNotContain(activas, categoría => categoría.UrlId == eliminada.UrlId);
    }

    [Fact]
    public async Task CategoríaRepository_CuandoActualizaCategoriaReferenciada_ConservaNombreEnHistórico()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Categoría categoría, _) = await CrearTicketConCatalogosAsync(context);
        categoría.Nombre = "Nombre actualizado";
        ICategoríaRepository repository = new CategoríaRepository(context);

        await repository.UpdateAsync(categoría, TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Ticket ticketPersistido = await context.Tickets.SingleAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);
        Categoría categoríaPersistida = await context.Categorías.SingleAsync(
            item => item.Id == categoría.Id,
            TestContext.Current.CancellationToken);
        Assert.Equal(categoría.Id, ticketPersistido.CategoriaId);
        Assert.Equal("Nombre actualizado", categoríaPersistida.Nombre);
    }

    [Fact]
    public async Task CategoríaRepository_CuandoEliminaCategoriaConTicket_ConservaTicketYEsIdempotente()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Categoría categoría, _) = await CrearTicketConCatalogosAsync(context);
        ICategoríaRepository repository = new CategoríaRepository(context);

        await repository.DeleteAsync(categoría.UrlId, TestContext.Current.CancellationToken);
        await repository.DeleteAsync(categoría.UrlId, TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Ticket? conservado = await context.Tickets.SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);
        Assert.NotNull(conservado);
        Assert.Null(conservado!.CategoriaId);
    }

    [Fact]
    public async Task Database_PrioridadConCasingDistinto_RechazaDuplicadoActivoPeroPermiteInactivo()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var prioridad = CrearPrioridad("Alta integración");
        context.Prioridades.Add(prioridad);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Prioridades.Add(CrearPrioridad("ALTA INTEGRACIÓN"));

        await Assert.ThrowsAsync<DbUpdateException>(
            async () => await context.SaveChangesAsync(TestContext.Current.CancellationToken));
        context.ChangeTracker.Clear();
        prioridad = await context.Prioridades.SingleAsync(
            item => item.UrlId == prioridad.UrlId,
            TestContext.Current.CancellationToken);
        prioridad.EstaActiva = false;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Prioridades.Add(CrearPrioridad("ALTA INTEGRACIÓN"));

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(1, await context.Prioridades.CountAsync(
            item => item.EstaActiva && item.Nombre == "ALTA INTEGRACIÓN",
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PrioridadRepository_CuandoPaginaLista_DevuelveDiezElementosConOrdenEstable()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        for (int indice = 1; indice <= 12; indice++)
        {
            context.Prioridades.Add(CrearPrioridad($"Prioridad integración {indice:00}", 100 + indice));
        }

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IPrioridadRepository repository = new PrioridadRepository(context);
        int totalAntes = await context.Prioridades.CountAsync(TestContext.Current.CancellationToken);

        var página = await repository.GetPageAsync(
            new PrioridadesQuery(2),
            10,
            TestContext.Current.CancellationToken);

        Assert.Equal(totalAntes, página.TotalCount);
        Assert.Equal(totalAntes - 10, página.Items.Count);
        Assert.Equal(
            [
                "Prioridad integración 07",
                "Prioridad integración 08",
                "Prioridad integración 09",
                "Prioridad integración 10",
                "Prioridad integración 11",
                "Prioridad integración 12"
            ],
            página.Items.Where(item => item.Nombre.StartsWith("Prioridad integración", StringComparison.Ordinal))
                .Select(item => item.Nombre));
    }

    [Fact]
    public async Task PrioridadRepository_CuandoFiltraPorEstado_DevuelveSoloElEstadoSolicitado()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var prioridadActiva = CrearPrioridad("Prioridad filtro activa");
        var prioridadInactiva = CrearPrioridad("Prioridad filtro inactiva");
        prioridadInactiva.EstaActiva = false;
        context.Prioridades.AddRange(prioridadActiva, prioridadInactiva);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IPrioridadRepository repository = new PrioridadRepository(context);

        PagedResult<PrioridadData> activas = await repository.GetPageAsync(
            new PrioridadesQuery(EstaActiva: true),
            10,
            TestContext.Current.CancellationToken);
        PagedResult<PrioridadData> inactivas = await repository.GetPageAsync(
            new PrioridadesQuery(EstaActiva: false),
            10,
            TestContext.Current.CancellationToken);

        Assert.All(activas.Items, prioridad => Assert.True(prioridad.EstaActiva));
        Assert.Contains(activas.Items, prioridad => prioridad.UrlId == prioridadActiva.UrlId);
        Assert.All(inactivas.Items, prioridad => Assert.False(prioridad.EstaActiva));
        Assert.Equal([prioridadInactiva.UrlId], inactivas.Items.Select(prioridad => prioridad.UrlId));
        Assert.Equal(inactivas.Items.Count, inactivas.TotalCount);
    }

    [Fact]
    public async Task PrioridadRepository_CuandoConsultaActivas_ExcluyeInactivasYOrdena()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Prioridad segunda = CrearPrioridad("Prioridad activa segunda", 102);
        Prioridad primera = CrearPrioridad("Prioridad activa primera", 101);
        Prioridad inactiva = CrearPrioridad("Prioridad inactiva", 100);
        Prioridad eliminada = CrearPrioridad("Prioridad eliminada", 103);
        inactiva.EstaActiva = false;
        context.Prioridades.AddRange(segunda, inactiva, primera, eliminada);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Prioridades.Remove(eliminada);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        IReadOnlyCollection<PrioridadData> activas = await new PrioridadRepository(context)
            .GetActiveAsync(TestContext.Current.CancellationToken);

        Assert.Equal([primera.UrlId, segunda.UrlId], activas
            .Where(prioridad => prioridad.UrlId == primera.UrlId || prioridad.UrlId == segunda.UrlId)
            .Select(prioridad => prioridad.UrlId));
        Assert.DoesNotContain(activas, prioridad => prioridad.UrlId == inactiva.UrlId);
        Assert.DoesNotContain(activas, prioridad => prioridad.UrlId == eliminada.UrlId);
    }

    [Fact]
    public async Task UsuarioRepository_CuandoConsultaDestinatarios_IncluyeSoloAgentesYAdministradores()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (System.Ulid agenteUrlId, System.Ulid administradorUrlId, System.Ulid solicitanteUrlId) =
            await AgregarUsuariosConRolesAsync(context);

        var repository = new UsuarioRepository(context);
        IReadOnlyCollection<TicketRecipientData> destinatarios = await repository
            .GetTicketRecipientsAsync(TestContext.Current.CancellationToken);
        TicketRecipientData? agente = await repository.GetTicketRecipientByUrlIdAsync(
            agenteUrlId, TestContext.Current.CancellationToken);
        TicketRecipientData? administrador = await repository.GetTicketRecipientByUrlIdAsync(
            administradorUrlId, TestContext.Current.CancellationToken);
        TicketRecipientData? solicitante = await repository.GetTicketRecipientByUrlIdAsync(
            solicitanteUrlId, TestContext.Current.CancellationToken);

        Assert.Equal(["administrador", "agente"], destinatarios.Select(usuario => usuario.Nombre));
        Assert.All(destinatarios, usuario => Assert.NotEqual(0, usuario.UsuarioId));
        Assert.DoesNotContain(destinatarios, usuario => usuario.Nombre == "administrador-eliminado");
        Assert.NotNull(agente);
        Assert.NotNull(administrador);
        Assert.Null(solicitante);
    }

    [Fact]
    public async Task PrioridadRepository_CuandoOperaSobreMedia_RechazaCambiosYConservaRegistro()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Prioridad media = await context.Prioridades.SingleAsync(
            prioridad => prioridad.Nombre == "Media",
            TestContext.Current.CancellationToken);
        IPrioridadRepository repository = new PrioridadRepository(context);
        var mediaEditada = new Prioridad
        {
            Id = media.Id,
            UrlId = media.UrlId,
            Nombre = "Media editada",
            EstaActiva = true,
            Orden = media.Orden
        };

        bool actualizada = await repository.UpdateAsync(mediaEditada, TestContext.Current.CancellationToken);
        await repository.DeleteAsync(media.UrlId, TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Prioridad? conservada = await context.Prioridades.SingleOrDefaultAsync(
            item => item.UrlId == media.UrlId,
            TestContext.Current.CancellationToken);
        Assert.False(actualizada);
        Assert.NotNull(conservada);
        Assert.Equal("Media", conservada!.Nombre);
    }

    [Fact]
    public async Task PrioridadRepository_CuandoEliminaPrioridadConTicket_ConservaTicketYEsIdempotente()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, _, Prioridad prioridad) = await CrearTicketConCatalogosAsync(context);
        IPrioridadRepository repository = new PrioridadRepository(context);

        await repository.DeleteAsync(prioridad.UrlId, TestContext.Current.CancellationToken);
        await repository.DeleteAsync(prioridad.UrlId, TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Ticket? conservado = await context.Tickets.SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);
        Assert.NotNull(conservado);
        Assert.Null(conservado!.PrioridadId);
    }

    [Fact]
    public async Task SaveChangesAsync_CuandoEliminaTicket_AplicaBorradoLogicoYFiltro()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var categoría = new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Categoría eliminable",
            EstaActiva = true
        };
        context.Categorías.Add(categoría);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var solicitante = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "solicitante-eliminable"
        };
        context.Users.Add(solicitante);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Ticket eliminable",
            CategoriaId = categoría.Id,
            PrioridadId = 1,
            SolicitanteId = solicitante.Id
        };
        context.Entry(ticket).State = EntityState.Added;
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Ticket? visible = await context.Tickets.SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);
        Ticket? eliminado = await context.Tickets.IgnoreQueryFilters().SingleOrDefaultAsync(
            item => item.Id == ticket.Id,
            TestContext.Current.CancellationToken);

        Assert.Null(visible);
        Assert.NotNull(eliminado);
        Assert.True(eliminado!.EstaEliminado);
        Assert.NotNull(eliminado.FechaEliminacion);
    }

    [Fact]
    public async Task SaveChangesAsync_CuandoGuardaYEliminaComentario_AplicaRelacionesAuditoriaYBorradoLogico()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var autor = new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = "autor-comentario"
        };
        context.Users.Add(autor);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Ticket con comentario",
            SolicitanteId = autor.Id
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var comentario = new Comentario
        {
            UrlId = System.Ulid.NewUlid(),
            TicketId = ticket.Id,
            UsuarioId = autor.Id,
            Contenido = new string('a', 500)
        };
        DateTime antes = DateTime.UtcNow;
        context.Comentarios.Add(comentario);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        DateTime después = DateTime.UtcNow;

        Assert.InRange(comentario.FechaCreacion, antes, después);
        Assert.InRange(comentario.FechaModificacion, antes, después);
        Assert.False(comentario.EstaEliminado);
        Assert.Equal(500, comentario.Contenido.Length);
        Assert.Equal(ticket.Id, comentario.TicketId);
        Assert.Equal(autor.Id, comentario.UsuarioId);
        Assert.Equal(26, comentario.UrlId.ToString().Length);

        context.Comentarios.Remove(comentario);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        DateTime fechaEliminacion = comentario.FechaEliminacion!.Value;
        context.Comentarios.Remove(comentario);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        Comentario? visible = await context.Comentarios.SingleOrDefaultAsync(
            item => item.Id == comentario.Id,
            TestContext.Current.CancellationToken);
        Comentario? eliminado = await context.Comentarios.IgnoreQueryFilters().SingleOrDefaultAsync(
            item => item.Id == comentario.Id,
            TestContext.Current.CancellationToken);

        Assert.Null(visible);
        Assert.NotNull(eliminado);
        Assert.True(eliminado!.EstaEliminado);
        Assert.Equal(fechaEliminacion, eliminado.FechaEliminacion);
    }

    [Fact]
    public async Task ComentarioRepository_CuandoAgregaComentario_PersisteYProyectaAutor()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Usuario solicitante) = await CrearTicketConSolicitanteAsync(context, "autor-repositorio");
        var repository = new ComentarioRepository(context);
        ComentarioTicketData? ticketData = await repository.GetTicketDataAsync(
            ticket.UrlId, TestContext.Current.CancellationToken);
        var comentario = CrearComentario(ticket, solicitante, "Comentario persistido");

        await repository.AddAsync(comentario, TestContext.Current.CancellationToken);
        PagedResult<ComentarioData> página = await repository.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(), 10, TestContext.Current.CancellationToken);
        ComentarioData dato = Assert.Single(página.Items);

        Assert.NotNull(ticketData);
        Assert.Equal(ticket.SolicitanteId, ticketData!.SolicitanteId);
        Assert.Equal(ticket.Estado, ticketData.Estado);
        Assert.Equal(comentario.UrlId, dato.UrlId);
        Assert.Equal(comentario.Contenido, dato.Contenido);
        Assert.Equal(solicitante.UserName, dato.NombreUsuario);
    }

    [Fact]
    public async Task ComentarioRepository_CuandoPaginaPorTicket_DevuelveDiezEnOrdenEstableYExcluyeOtroTicket()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Usuario autor, List<Comentario> comentarios, Comentario otroComentario) =
            await CrearComentariosParaPaginacionAsync(context, 12);
        var repository = new ComentarioRepository(context);

        PagedResult<ComentarioData> primera = await repository.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(1), 10, TestContext.Current.CancellationToken);
        PagedResult<ComentarioData> segunda = await repository.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(2), 10, TestContext.Current.CancellationToken);

        Assert.Equal(12, primera.TotalCount);
        Assert.Equal(10, primera.Items.Count);
        Assert.Equal(2, segunda.Items.Count);
        Assert.Equal(comentarios.OrderByDescending(item => item.Id).Select(item => item.UrlId),
            primera.Items.Concat(segunda.Items).Select(item => item.UrlId));
        Assert.DoesNotContain(otroComentario.UrlId, primera.Items.Concat(segunda.Items).Select(item => item.UrlId));
        Assert.All(primera.Items.Concat(segunda.Items), item => Assert.Equal(autor.UserName, item.NombreUsuario));
    }

    [Fact]
    public async Task ComentarioRepository_CuandoEliminaComentario_EliminacionEsIdempotenteYFiltrada()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Usuario autor) = await CrearTicketConSolicitanteAsync(context, "autor-eliminacion");
        var repository = new ComentarioRepository(context);
        var comentario = CrearComentario(ticket, autor, "Comentario eliminable");
        await repository.AddAsync(comentario, TestContext.Current.CancellationToken);

        Assert.True(await repository.DeleteAsync(ticket.UrlId, comentario.UrlId, TestContext.Current.CancellationToken));
        Assert.True(await repository.DeleteAsync(ticket.UrlId, comentario.UrlId, TestContext.Current.CancellationToken));
        PagedResult<ComentarioData> página = await repository.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(), 10, TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();
        Comentario eliminado = await context.Comentarios.IgnoreQueryFilters().SingleAsync(
            item => item.UrlId == comentario.UrlId, TestContext.Current.CancellationToken);

        Assert.Empty(página.Items);
        Assert.True(eliminado.EstaEliminado);
        Assert.NotNull(eliminado.FechaEliminacion);
    }

    [Fact]
    public async Task ComentarioRepository_CuandoElComentarioPerteneceAOtroTicket_NoLoElimina()
    {
        await using ComercioWebDbContext context = CrearContexto();
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
        (Ticket ticket, Usuario autor) = await CrearTicketConSolicitanteAsync(context, "autor-ticket");
        (Ticket otroTicket, _) = await CrearTicketConSolicitanteAsync(context, "otro-ticket");
        var repository = new ComentarioRepository(context);
        var comentario = CrearComentario(ticket, autor, "Comentario protegido");
        await repository.AddAsync(comentario, TestContext.Current.CancellationToken);

        bool eliminado = await repository.DeleteAsync(
            otroTicket.UrlId, comentario.UrlId, TestContext.Current.CancellationToken);
        PagedResult<ComentarioData> página = await repository.GetPageAsync(
            ticket.UrlId, new ComentarioQuery(), 10, TestContext.Current.CancellationToken);

        Assert.False(eliminado);
        Assert.Contains(página.Items, item => item.UrlId == comentario.UrlId);
    }

    private static async Task<(Ticket Ticket, Usuario Solicitante)> CrearTicketConSolicitanteAsync(
        ComercioWebDbContext context,
        string nombre)
    {
        var solicitante = new Usuario { UrlId = System.Ulid.NewUlid(), UserName = nombre };
        context.Users.Add(solicitante);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = $"Ticket de {nombre}",
            SolicitanteId = solicitante.Id
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return (ticket, solicitante);
    }

    private static Comentario CrearComentario(Ticket ticket, Usuario autor, string contenido)
    {
        return new Comentario
        {
            UrlId = System.Ulid.NewUlid(),
            TicketId = ticket.Id,
            UsuarioId = autor.Id,
            Contenido = contenido
        };
    }

    private static async Task<(Ticket Ticket, Usuario Autor, List<Comentario> Comentarios, Comentario OtroComentario)>
        CrearComentariosParaPaginacionAsync(ComercioWebDbContext context, int cantidad)
    {
        (Ticket ticket, Usuario autor) = await CrearTicketConSolicitanteAsync(context, "autor-paginacion");
        (Ticket otroTicket, Usuario otroAutor) = await CrearTicketConSolicitanteAsync(context, "otro-autor");
        List<Comentario> comentarios = Enumerable.Range(1, cantidad)
            .Select(indice => CrearComentario(ticket, autor, $"Comentario {indice:00}"))
            .ToList();
        Comentario otroComentario = CrearComentario(otroTicket, otroAutor, "Otro ticket");
        context.Comentarios.AddRange(comentarios.Append(otroComentario));
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return (ticket, autor, comentarios, otroComentario);
    }

    private static ComercioWebDbContext CrearContexto()
    {
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        var interceptor = new AuditoriaInterceptor(usuarioActual);
        var options = new DbContextOptionsBuilder<ComercioWebDbContext>()
            .UseSqlServer(ObtenerCadenaConexion())
            .AddInterceptors(interceptor)
            .Options;
        return new ComercioWebDbContext(options);
    }

    private static async Task<(System.Ulid AgenteUrlId, System.Ulid AdministradorUrlId, System.Ulid SolicitanteUrlId)>
        AgregarUsuariosConRolesAsync(ComercioWebDbContext context)
    {
        var administrador = new Rol { Name = "Administrador", NormalizedName = "ADMINISTRADOR", UrlId = System.Ulid.NewUlid() };
        var agente = new Rol { Name = "Agente", NormalizedName = "AGENTE", UrlId = System.Ulid.NewUlid() };
        var solicitante = new Rol { Name = "Solicitante", NormalizedName = "SOLICITANTE", UrlId = System.Ulid.NewUlid() };
        context.Roles.AddRange(administrador, agente, solicitante);
        var usuarioAdministrador = CrearUsuarioIntegracion("administrador");
        var usuarioAgente = CrearUsuarioIntegracion("agente");
        var usuarioSolicitante = CrearUsuarioIntegracion("solicitante");
        var usuarioEliminado = CrearUsuarioIntegracion("administrador-eliminado");
        context.Users.AddRange(usuarioAdministrador, usuarioAgente, usuarioSolicitante, usuarioEliminado);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.UserRoles.AddRange(
            new IdentityUserRole<int> { UserId = usuarioAdministrador.Id, RoleId = administrador.Id },
            new IdentityUserRole<int> { UserId = usuarioAgente.Id, RoleId = agente.Id },
            new IdentityUserRole<int> { UserId = usuarioSolicitante.Id, RoleId = solicitante.Id },
            new IdentityUserRole<int> { UserId = usuarioEliminado.Id, RoleId = administrador.Id });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Users.Remove(usuarioEliminado);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return (usuarioAgente.UrlId, usuarioAdministrador.UrlId, usuarioSolicitante.UrlId);
    }

    private static Usuario CrearUsuarioIntegracion(string nombre)
    {
        return new Usuario
        {
            UrlId = System.Ulid.NewUlid(),
            UserName = nombre,
            NormalizedUserName = nombre.ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString()
        };
    }

    private static async Task<(Ticket Ticket, Categoría Categoría, Prioridad Prioridad)> CrearTicketConCatalogosAsync(
        ComercioWebDbContext context)
    {
        var categoría = new Categoría { UrlId = System.Ulid.NewUlid(), Nombre = "Eliminable", EstaActiva = true };
        var prioridad = new Prioridad
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = "Urgente eliminable",
            EstaActiva = true
        };
        var solicitante = new Usuario { UrlId = System.Ulid.NewUlid(), UserName = "solicitante-set-null" };
        context.AddRange(categoría, prioridad, solicitante);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var ticket = new Ticket
        {
            UrlId = System.Ulid.NewUlid(),
            Titulo = "Ticket con catálogos",
            CategoriaId = categoría.Id,
            PrioridadId = prioridad.Id,
            SolicitanteId = solicitante.Id
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return (ticket, categoría, prioridad);
    }

    private static Categoría CrearCategoria(string nombre, int orden = 0)
    {
        return new Categoría
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = nombre,
            EstaActiva = true,
            Orden = orden
        };
    }

    private static Prioridad CrearPrioridad(string nombre, int orden = 0)
    {
        return new Prioridad
        {
            UrlId = System.Ulid.NewUlid(),
            Nombre = nombre,
            EstaActiva = true,
            Orden = orden
        };
    }

    private static string ObtenerCadenaConexion()
    {
        string nombreBase = $"ComercioWeb_Integration_{Guid.NewGuid():N}";
        return $"Server=(localdb)\\mssqllocaldb;Database={nombreBase};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    }
}
