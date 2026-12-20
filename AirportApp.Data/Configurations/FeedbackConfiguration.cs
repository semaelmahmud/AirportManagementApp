using AirportApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirportApp.Data.Configurations;

/// <summary>Feedbacks tablosunun kuralları.</summary>
public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.Property(f => f.Subject).HasMaxLength(150).IsRequired();
        builder.Property(f => f.Message).HasMaxLength(2000).IsRequired();
        builder.Property(f => f.Category).HasMaxLength(50);
        builder.Property(f => f.ContactName).HasMaxLength(100);
        builder.Property(f => f.Response).HasMaxLength(2000);
        builder.Property(f => f.RespondedBy).HasMaxLength(50);

        // Yolcu silinirse geri bildirim kalır, bağlantı boşaltılır.
        builder.HasOne(f => f.Passenger)
               .WithMany()
               .HasForeignKey(f => f.PassengerId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
