using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _db;

    public BookingRepository(ApplicationDbContext db) => _db = db;

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<Booking?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
                .ThenInclude(r => r.Property)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IReadOnlyList<Booking>> GetByGuestIdAsync(Guid guestId, CancellationToken ct = default) =>
        await _db.Bookings
            .Include(b => b.Room).ThenInclude(r => r.Property)
            .Where(b => b.GuestId == guestId)
            .OrderByDescending(b => b.CreatedOnUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default) =>
        await _db.Bookings.Where(b => b.RoomId == roomId).ToListAsync(ct);

    public void Add(Booking booking) => _db.Bookings.Add(booking);
    public void Update(Booking booking) => _db.Bookings.Update(booking);
}
