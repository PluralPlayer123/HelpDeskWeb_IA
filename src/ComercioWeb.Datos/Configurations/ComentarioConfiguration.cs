using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class ComentarioConfiguration : IEntityTypeConfiguration<Comentario>
{
    public void Configure(EntityTypeBuilder<Comentario> builder)
    {
        builder.ToTable("Comentarios");
        builder.HasKey(comentario => comentario.Id);
        builder.Property(comentario => comentario.Id).ValueGeneratedOnAdd();
        builder.Property(comentario => comentario.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(comentario => comentario.UrlId).IsUnique();
        builder.Property(comentario => comentario.Contenido).HasMaxLength(500).IsRequired();
        builder.Property(comentario => comentario.FechaCreacion).IsRequired();
        builder.Property(comentario => comentario.FechaModificacion).IsRequired();
        builder.Property(comentario => comentario.EstaEliminado).IsRequired();

        builder.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(comentario => comentario.TicketId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(comentario => comentario.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}