using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class PrioridadConfiguration : IEntityTypeConfiguration<Prioridad>
{
    public void Configure(EntityTypeBuilder<Prioridad> builder)
    {
        builder.ToTable("Prioridades");
        builder.HasKey(prioridad => prioridad.Id);
        builder.Property(prioridad => prioridad.Id).ValueGeneratedOnAdd();
        builder.Property(prioridad => prioridad.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(prioridad => prioridad.UrlId).IsUnique();
        builder.Property(prioridad => prioridad.Nombre)
            .HasMaxLength(150)
            .UseCollation("Latin1_General_100_CI_AS")
            .IsRequired();
        builder.Property(prioridad => prioridad.Descripción).HasMaxLength(4000);
        builder.Property(prioridad => prioridad.EstaActiva).IsRequired();
        builder.Property(prioridad => prioridad.EstaEliminado).IsRequired();
        builder.HasIndex(prioridad => prioridad.Nombre)
            .IsUnique()
            .HasFilter("[EstaEliminado] = 0 AND [EstaActiva] = 1");
    }
}
