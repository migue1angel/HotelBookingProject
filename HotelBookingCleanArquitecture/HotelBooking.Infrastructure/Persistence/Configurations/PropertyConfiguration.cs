using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.Infrastructure.Persistence.Configurations;

public sealed class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.Type).IsRequired();
        builder.Property(p => p.Status).IsRequired();
        builder.Property(p => p.MainImageUrl).HasMaxLength(512);
        builder.Property(p => p.AverageRating).HasPrecision(3, 2);

        // Value Object: Address owned entity (no separate table)
        builder.OwnsOne(p => p.Address, ab =>
        {
            ab.Property(a => a.Street).HasColumnName("Street").IsRequired().HasMaxLength(250);
            ab.Property(a => a.City).HasColumnName("City").IsRequired().HasMaxLength(100);
            ab.Property(a => a.State).HasColumnName("State").HasMaxLength(100);
            ab.Property(a => a.Country).HasColumnName("Country").IsRequired().HasMaxLength(2);
            ab.Property(a => a.ZipCode).HasColumnName("ZipCode").IsRequired().HasMaxLength(20);
        });

        builder.HasIndex(p => new { p.HostId, p.Name });

        builder.HasMany(p => p.Rooms)
               .WithOne(r => r.Property)
               .HasForeignKey(r => r.PropertyId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Reviews)
               .WithOne(r => r.Property)
               .HasForeignKey(r => r.PropertyId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
