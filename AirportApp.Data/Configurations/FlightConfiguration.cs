using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Flights tablosunun kuralları ve ilişkileri.</summary>
public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.Property(f => f.FlightNumber).HasMaxLength(10).IsRequired();
        builder.Property(f => f.Gate).HasMaxLength(5);
        builder.Property(f => f.BasePrice).HasPrecision(18, 2);   // 18 hane, 2'si kuruş

        // Aynı uçuş numarası aynı saatte iki kez olamaz.
        builder.HasIndex(f => new { f.FlightNumber, f.DepartureTime }).IsUnique();

        // Bir havayolunun çok uçuşu olur (bire-çok).
        // Restrict: uçuşu olan havayolu silinemez.
        builder.HasOne(f => f.Airline)
               .WithMany(a => a.Flights)
               .HasForeignKey(f => f.AirlineId)
               .OnDelete(DeleteBehavior.Restrict);

        // Bir uçuşun iki ayrı havalimanı ilişkisi var: kalkış ve varış.
        builder.HasOne(f => f.DepartureAirport)
               .WithMany()
               .HasForeignKey(f => f.DepartureAirportId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.ArrivalAirport)
               .WithMany()
               .HasForeignKey(f => f.ArrivalAirportId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
