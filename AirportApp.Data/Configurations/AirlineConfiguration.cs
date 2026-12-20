using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Airlines tablosunun kuralları.</summary>
public class AirlineConfiguration : IEntityTypeConfiguration<Airline>
{
    public void Configure(EntityTypeBuilder<Airline> builder)
    {
        builder.Property(a => a.IataCode).HasMaxLength(2).IsRequired();
        builder.HasIndex(a => a.IataCode).IsUnique();
        builder.Property(a => a.Name).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Country).HasMaxLength(100);
        builder.Property(a => a.TicketPrefix).HasMaxLength(3).IsFixedLength().IsRequired();
    }
}
