using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Status).IsRequired();
        builder.Property(p => p.ExternalPaymentId).HasMaxLength(200);
        builder.Property(p => p.FailureReason).HasMaxLength(500);

        builder.OwnsOne(p => p.Amount, mb =>
        {
            mb.Property(m => m.Amount).HasColumnName("Amount").IsRequired().HasPrecision(18, 2);
            mb.Property(m => m.Currency).HasColumnName("Currency").IsRequired().HasMaxLength(3);
        });
    }
}
