using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.CheckIn).IsRequired();
        builder.Property(b => b.CheckOut).IsRequired();
        builder.Property(b => b.GuestCount).IsRequired();
        builder.Property(b => b.Status).IsRequired();
        builder.Property(b => b.CancellationReason).HasMaxLength(500);

        builder.OwnsOne(b => b.TotalAmount, mb =>
        {
            mb.Property(m => m.Amount)
              .HasColumnName("TotalAmount")
              .IsRequired()
              .HasPrecision(18, 2);

            mb.Property(m => m.Currency)
              .HasColumnName("TotalAmountCurrency")
              .IsRequired()
              .HasMaxLength(3);
        });

        builder.HasIndex(b => b.GuestId);
        builder.HasIndex(b => new { b.RoomId, b.CheckIn, b.CheckOut });

        builder.HasOne(b => b.Payment)
               .WithOne(p => p.Booking)
               .HasForeignKey<Payment>(p => p.BookingId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Review)
               .WithOne(r => r.Booking)
               .HasForeignKey<Review>(r => r.BookingId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
