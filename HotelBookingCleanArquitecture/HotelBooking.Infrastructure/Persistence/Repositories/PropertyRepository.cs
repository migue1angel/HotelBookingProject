using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public sealed class PropertyRepository : IPropertyRepository
{
    private readonly ApplicationDbContext _db;

    public PropertyRepository(ApplicationDbContext db) => _db = db;

    public async Task<Property?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Properties
            .Include(p => p.Host)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Property?> GetByIdWithRoomsAsync(Guid id, CancellationToken ct = default) =>
        await _db.Properties
            .Include(p => p.Host)
            .Include(p => p.Rooms)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Property>> SearchAsync(PropertySearchFilter filter, CancellationToken ct = default)
    {
        var query = _db.Properties
            .Include(p => p.Rooms)
            .Where(p => p.Status == PropertyStatus.Active)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(p => p.Address.City.ToLower().Contains(filter.City.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Country))
            query = query.Where(p => p.Address.Country == filter.Country.ToUpper());

        if (filter.MaxPricePerNight.HasValue)
            query = query.Where(p => p.Rooms.Any(r => r.PricePerNight.Amount <= filter.MaxPricePerNight.Value));

        if (filter.Guests.HasValue)
            query = query.Where(p => p.Rooms.Any(r => r.MaxGuests >= filter.Guests.Value));

        // TODO: Add date availability filtering (exclude properties with no available rooms for the dates)
        // Hint: use a subquery checking Bookings table for the room overlap condition

        return await query
            .OrderByDescending(p => p.AverageRating)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Property>> GetByHostIdAsync(Guid hostId, CancellationToken ct = default) =>
        await _db.Properties
            .Where(p => p.HostId == hostId)
            .Include(p => p.Rooms)
            .ToListAsync(ct);

    public void Add(Property property) => _db.Properties.Add(property);
    public void Update(Property property) => _db.Properties.Update(property);
}
