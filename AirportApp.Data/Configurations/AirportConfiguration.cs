using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Airports tablosunun kuralları.</summary>
public class AirportConfiguration : IEntityTypeConfiguration<Airport>
{
    public void Configure(EntityTypeBuilder<Airport> builder)
    {
        builder.Property(a => a.IataCode).HasMaxLength(3).IsRequired();
        builder.HasIndex(a => a.IataCode).IsUnique();   // aynı kod iki kez eklenemez
        builder.Property(a => a.Name).HasMaxLength(150).IsRequired();
        builder.Property(a => a.City).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Country).HasMaxLength(100).IsRequired();
    }
}
