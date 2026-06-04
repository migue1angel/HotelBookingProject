using HotelBooking.Domain.Entities;
using HotelBooking.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.Role).IsRequired();
        builder.Property(u => u.ProfilePictureUrl).HasMaxLength(512);
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);

        // Value Object: Email owned entity
        builder.OwnsOne(u => u.Email, eb =>
        {
            eb.Property(e => e.Value)
              .HasColumnName("Email")
              .IsRequired()
              .HasMaxLength(Email.MaxLength);

            eb.HasIndex(e => e.Value).IsUnique();
        });

        builder.HasMany(u => u.RefreshTokens)
               .WithOne(rt => rt.User)
               .HasForeignKey(rt => rt.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Properties)
               .WithOne(p => p.Host)
               .HasForeignKey(p => p.HostId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Bookings)
               .WithOne(b => b.Guest)
               .HasForeignKey(b => b.GuestId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
