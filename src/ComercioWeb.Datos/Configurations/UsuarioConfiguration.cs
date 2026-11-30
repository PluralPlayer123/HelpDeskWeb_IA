using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(usuario => usuario.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(usuario => usuario.UrlId).IsUnique();
        builder.HasIndex(usuario => usuario.Email).IsUnique();
        builder.Property(usuario => usuario.FechaCreacion).IsRequired();
        builder.Property(usuario => usuario.FechaModificacion).IsRequired();
        builder.Property(usuario => usuario.EstaEliminado).IsRequired();
        builder.Property(usuario => usuario.DebeCambiarContraseña).IsRequired();
    }
}
