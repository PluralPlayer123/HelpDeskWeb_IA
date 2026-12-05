using ComercioWeb.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComercioWeb.Datos.Configurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.HasKey(ticket => ticket.Id);
        builder.Property(ticket => ticket.Id).ValueGeneratedOnAdd();
        builder.Property(ticket => ticket.UrlId)
            .HasColumnType("char(26)")
            .HasMaxLength(26)
            .IsFixedLength()
            .IsRequired()
            .HasConversion(
                urlId => urlId.ToString(),
                valor => System.Ulid.Parse(valor));
        builder.HasIndex(ticket => ticket.UrlId).IsUnique();
        builder.Property(ticket => ticket.Titulo).HasMaxLength(150).IsRequired();
        builder.Property(ticket => ticket.Descripcion).HasMaxLength(4000);
        builder.Property(ticket => ticket.Estado).IsRequired();
        builder.Property(ticket => ticket.FechaCreacion).IsRequired();
        builder.Property(ticket => ticket.FechaModificacion).IsRequired();
        builder.Property(ticket => ticket.EstaEliminado).IsRequired();

        builder.HasOne<Categoría>()
            .WithMany()
            .HasForeignKey(ticket => ticket.CategoriaId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
        builder.HasOne<Prioridad>()
            .WithMany()
            .HasForeignKey(ticket => ticket.PrioridadId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(ticket => ticket.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(ticket => ticket.AgenteAsignadoId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
