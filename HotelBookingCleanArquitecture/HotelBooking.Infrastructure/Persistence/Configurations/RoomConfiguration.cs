using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Description).IsRequired().HasMaxLength(1000);
        builder.Property(r => r.MaxGuests).IsRequired();
        builder.Property(r => r.Status).IsRequired();

        // Value Object: Money owned entity
        builder.OwnsOne(r => r.PricePerNight, mb =>
        {
            mb.Property(m => m.Amount)
              .HasColumnName("PricePerNight")
              .IsRequired()
              .HasPrecision(18, 2);

            mb.Property(m => m.Currency)
              .HasColumnName("Currency")
              .IsRequired()
              .HasMaxLength(3);
        });

        builder.HasMany(r => r.Bookings)
               .WithOne(b => b.Room)
               .HasForeignKey(b => b.RoomId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
