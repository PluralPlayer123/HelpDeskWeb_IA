using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.Property(rol => rol.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(rol => rol.UrlId).IsUnique();
        builder.Property(rol => rol.FechaCreacion).IsRequired();
        builder.Property(rol => rol.FechaModificacion).IsRequired();
        builder.Property(rol => rol.EstaEliminado).IsRequired();
    }
}
