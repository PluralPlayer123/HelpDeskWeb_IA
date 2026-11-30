using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Common;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ComercioWeb.Datos.Interceptors;

public sealed class AuditoriaInterceptor(IUsuarioActual usuarioActual) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        DateTime ahora = DateTime.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is EntidadAuditable entidad)
            {
                ApplyAudit(entidad, entry.State, ahora);
            }
            else if (entry.Entity is Usuario usuario)
            {
                ApplyAudit(usuario, entry.State, ahora);
            }
            else if (entry.Entity is Rol rol)
            {
                ApplyAudit(rol, entry.State, ahora);
            }

            if (entry.State == EntityState.Deleted && IsAuditable(entry.Entity))
            {
                entry.State = EntityState.Modified;
            }
        }
    }

    private static bool IsAuditable(object entidad)
    {
        return entidad is EntidadAuditable or Usuario or Rol;
    }

    private void ApplyAudit(EntidadAuditable entidad, EntityState state, DateTime ahora)
    {
        if (state == EntityState.Deleted)
        {
            entidad.EstaEliminado = true;
            entidad.FechaEliminacion ??= ahora;
            entidad.FechaModificacion = ahora;
            entidad.ModificadoPorId = usuarioActual.UsuarioId;
        }
        else if (state == EntityState.Added)
        {
            entidad.FechaCreacion = ahora;
            entidad.FechaModificacion = ahora;
            entidad.CreadoPorId = usuarioActual.UsuarioId;
            entidad.ModificadoPorId = usuarioActual.UsuarioId;
        }
        else if (state == EntityState.Modified)
        {
            entidad.FechaModificacion = ahora;
            entidad.ModificadoPorId = usuarioActual.UsuarioId;
        }
    }

    private void ApplyAudit(Usuario usuario, EntityState state, DateTime ahora)
    {
        ApplyIdentityAudit(
            state,
            ahora,
            usuario.EstaEliminado,
            usuario.FechaEliminacion,
            usuario.FechaCreacion,
            usuario.FechaModificacion,
            (estaEliminado, fechaEliminacion, fechaCreacion, fechaModificacion) =>
            {
                usuario.EstaEliminado = estaEliminado;
                usuario.FechaEliminacion = fechaEliminacion;
                usuario.FechaCreacion = fechaCreacion;
                usuario.FechaModificacion = fechaModificacion;
            },
            (creadoPorId, modificadoPorId) =>
            {
                usuario.CreadoPorId = creadoPorId;
                usuario.ModificadoPorId = modificadoPorId;
            });
    }

    private void ApplyAudit(Rol rol, EntityState state, DateTime ahora)
    {
        ApplyIdentityAudit(
            state,
            ahora,
            rol.EstaEliminado,
            rol.FechaEliminacion,
            rol.FechaCreacion,
            rol.FechaModificacion,
            (estaEliminado, fechaEliminacion, fechaCreacion, fechaModificacion) =>
            {
                rol.EstaEliminado = estaEliminado;
                rol.FechaEliminacion = fechaEliminacion;
                rol.FechaCreacion = fechaCreacion;
                rol.FechaModificacion = fechaModificacion;
            },
            (creadoPorId, modificadoPorId) =>
            {
                rol.CreadoPorId = creadoPorId;
                rol.ModificadoPorId = modificadoPorId;
            });
    }

    private void ApplyIdentityAudit(
        EntityState state,
        DateTime ahora,
        bool estaEliminado,
        DateTime? fechaEliminacion,
        DateTime fechaCreacion,
        DateTime fechaModificacion,
        Action<bool, DateTime?, DateTime, DateTime> setDates,
        Action<int?, int?> setUsers)
    {
        if (state == EntityState.Deleted)
        {
            setDates(true, fechaEliminacion ?? ahora, fechaCreacion, ahora);
            setUsers(null, usuarioActual.UsuarioId);
        }
        else if (state == EntityState.Added)
        {
            setDates(estaEliminado, fechaEliminacion, ahora, ahora);
            setUsers(usuarioActual.UsuarioId, usuarioActual.UsuarioId);
        }
        else if (state == EntityState.Modified)
        {
            setDates(estaEliminado, fechaEliminacion, fechaCreacion, ahora);
            setUsers(null, usuarioActual.UsuarioId);
        }
    }
}
