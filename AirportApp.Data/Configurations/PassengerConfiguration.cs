using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Passengers tablosunun kuralları.</summary>
public class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
{
    public void Configure(EntityTypeBuilder<Passenger> builder)
    {
        builder.Property(p => p.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Email).HasMaxLength(150);
        builder.Property(p => p.Phone).HasMaxLength(20);
        builder.Property(p => p.PassportNumber).HasMaxLength(9).IsRequired();
        builder.HasIndex(p => p.PassportNumber).IsUnique();   // bir pasaport = bir yolcu
        builder.Property(p => p.Nationality).HasMaxLength(60).IsRequired();
    }
}
