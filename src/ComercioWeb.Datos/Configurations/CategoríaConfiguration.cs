using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class CategoríaConfiguration : IEntityTypeConfiguration<Categoría>
{
    public void Configure(EntityTypeBuilder<Categoría> builder)
    {
        builder.ToTable("Categorías");
        builder.HasKey(categoría => categoría.Id);
        builder.Property(categoría => categoría.Id).ValueGeneratedOnAdd();
        builder.Property(categoría => categoría.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(categoría => categoría.UrlId).IsUnique();
        builder.Property(categoría => categoría.Nombre)
            .HasMaxLength(150)
            .UseCollation("Latin1_General_100_CI_AS")
            .IsRequired();
        builder.Property(categoría => categoría.Descripción).HasMaxLength(4000);
        builder.Property(categoría => categoría.EstaActiva).IsRequired();
        builder.Property(categoría => categoría.EstaEliminado).IsRequired();
        builder.HasIndex(categoría => categoría.Nombre)
            .IsUnique()
            .HasFilter("[EstaEliminado] = 0 AND [EstaActiva] = 1");
    }
}
