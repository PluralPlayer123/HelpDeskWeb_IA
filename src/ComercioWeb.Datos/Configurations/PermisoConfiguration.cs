using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("Permisos");
        builder.HasKey(permiso => permiso.Id);
        builder.Property(permiso => permiso.Id).ValueGeneratedOnAdd();
        builder.Property(permiso => permiso.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(permiso => permiso.Descripcion).HasMaxLength(250).IsRequired();
        builder.Property(permiso => permiso.Modulo).HasMaxLength(50).IsRequired();
        builder.HasIndex(permiso => permiso.Nombre).IsUnique();
    }
}
