using AirportApp.Entities;
using AirportApp.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Tickets tablosunun kuralları ve ilişkileri.</summary>
public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(t => t.TicketNumber).HasMaxLength(13).IsFixedLength().IsRequired();
        builder.HasIndex(t => t.TicketNumber).IsUnique();
        builder.Property(t => t.SeatNumber).HasMaxLength(3).IsRequired();
        builder.Property(t => t.Price).HasPrecision(18, 2);

        // Aynı uçuşta aynı koltuk iki kez satılamaz.
        // Filtre: iptal edilen biletin koltuğu tekrar satılabilsin.
        builder.HasIndex(t => new { t.FlightId, t.SeatNumber })
               .IsUnique()
               .HasFilter($"[Status] <> {(int)TicketStatus.Cancelled}");

        builder.HasOne(t => t.Flight)
               .WithMany(f => f.Tickets)
               .HasForeignKey(t => t.FlightId)
               .OnDelete(DeleteBehavior.Restrict);   // bileti olan uçuş silinemez

        builder.HasOne(t => t.Passenger)
               .WithMany(p => p.Tickets)
               .HasForeignKey(t => t.PassengerId)
               .OnDelete(DeleteBehavior.Restrict);   // bileti olan yolcu silinemez
    }
}
