using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public sealed class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _db;

    public RoomRepository(ApplicationDbContext db) => _db = db;

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Rooms.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<Room?> GetByIdWithBookingsAsync(Guid id, CancellationToken ct = default) =>
        await _db.Rooms
            .Include(r => r.Bookings)
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Room>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct = default) =>
        await _db.Rooms.Where(r => r.PropertyId == propertyId).ToListAsync(ct);

    public void Add(Room room) => _db.Rooms.Add(room);
    public void Update(Room room) => _db.Rooms.Update(room);
}
