using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class UsuarioPermisoConfiguration : IEntityTypeConfiguration<UsuarioPermiso>
{
    public void Configure(EntityTypeBuilder<UsuarioPermiso> builder)
    {
        builder.ToTable("UsuarioPermisos");
        builder.HasKey(usuarioPermiso => new { usuarioPermiso.UsuarioId, usuarioPermiso.PermisoId });
        builder.HasQueryFilter(usuarioPermiso => !usuarioPermiso.Usuario.EstaEliminado);
        builder.HasOne(usuarioPermiso => usuarioPermiso.Usuario)
            .WithMany()
            .HasForeignKey(usuarioPermiso => usuarioPermiso.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(usuarioPermiso => usuarioPermiso.Permiso)
            .WithMany()
            .HasForeignKey(usuarioPermiso => usuarioPermiso.PermisoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
