using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Payments tablosunun kuralları. Bilet ile bire-bir ilişki.</summary>
public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.CardHolder).HasMaxLength(100);
        builder.Property(p => p.MaskedCardNumber).HasMaxLength(25);
        builder.Property(p => p.CardBrand).HasMaxLength(30);
        builder.Property(p => p.ReferenceNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(p => p.ReferenceNumber).IsUnique();
        builder.Property(p => p.ProcessedBy).HasMaxLength(50);

        // Bire-bir: her biletin en fazla bir ödemesi olur.
        builder.HasOne(p => p.Ticket)
               .WithOne(t => t.Payment)
               .HasForeignKey<Payment>(p => p.TicketId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
