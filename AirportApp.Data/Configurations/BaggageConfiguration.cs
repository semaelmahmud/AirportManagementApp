using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Baggages tablosunun kuralları ve ilişkileri.</summary>
public class BaggageConfiguration : IEntityTypeConfiguration<Baggage>
{
    public void Configure(EntityTypeBuilder<Baggage> builder)
    {
        builder.Property(b => b.TagNumber).HasMaxLength(10).IsRequired();
        builder.HasIndex(b => b.TagNumber).IsUnique();
        builder.Property(b => b.WeightKg).HasPrecision(5, 2);   // örnek: 23.50

        builder.HasOne(b => b.Ticket)
               .WithMany(t => t.Baggages)
               .HasForeignKey(b => b.TicketId)
               .OnDelete(DeleteBehavior.Cascade);   // bilet silinirse bagajları da silinir
    }
}
