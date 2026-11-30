using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        builder.ToTable("RolPermisos");
        builder.HasKey(rolPermiso => new { rolPermiso.RolId, rolPermiso.PermisoId });
        builder.HasQueryFilter(rolPermiso => !rolPermiso.Rol.EstaEliminado);
        builder.HasOne(rolPermiso => rolPermiso.Rol)
            .WithMany()
            .HasForeignKey(rolPermiso => rolPermiso.RolId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(rolPermiso => rolPermiso.Permiso)
            .WithMany()
            .HasForeignKey(rolPermiso => rolPermiso.PermisoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
