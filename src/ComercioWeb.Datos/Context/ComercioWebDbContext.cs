using ComercioWeb.Entidades;
using ComercioWeb.Entidades.Common;
using ComercioWeb.Datos.Seed;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Context;

public sealed class ComercioWebDbContext(DbContextOptions<ComercioWebDbContext> options)
    : IdentityDbContext<Usuario, Rol, int>(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<Comentario> Comentarios => Set<Comentario>();

    public DbSet<Categoría> Categorías => Set<Categoría>();

    public DbSet<Prioridad> Prioridades => Set<Prioridad>();

    public DbSet<Permiso> Permisos => Set<Permiso>();

    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();

    public DbSet<UsuarioPermiso> UsuarioPermisos => Set<UsuarioPermiso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ComercioWebDbContext).Assembly);
        modelBuilder.Entity<Prioridad>().HasData(PrioridadSeed.Values);
        ApplyAuditFilters(modelBuilder);
    }

    private static void ApplyAuditFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(EntidadAuditable).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(
                    CreateAuditFilter(entityType.ClrType));
            }
        }

        modelBuilder.Entity<Usuario>().HasQueryFilter(usuario => !usuario.EstaEliminado);
        modelBuilder.Entity<Rol>().HasQueryFilter(rol => !rol.EstaEliminado);
    }

    private static System.Linq.Expressions.LambdaExpression CreateAuditFilter(Type entityType)
    {
        var parametro = System.Linq.Expressions.Expression.Parameter(entityType, "entidad");
        var propiedad = System.Linq.Expressions.Expression.Property(parametro, nameof(EntidadAuditable.EstaEliminado));
        var cuerpo = System.Linq.Expressions.Expression.Equal(
            propiedad,
            System.Linq.Expressions.Expression.Constant(false));
        return System.Linq.Expressions.Expression.Lambda(cuerpo, parametro);
    }
}
