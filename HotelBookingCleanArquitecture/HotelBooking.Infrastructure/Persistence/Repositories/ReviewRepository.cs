using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly ApplicationDbContext _db;

    public ReviewRepository(ApplicationDbContext db) => _db = db;

    public async Task<Review?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Reviews.Include(r => r.Guest).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<Review?> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default) =>
        await _db.Reviews.FirstOrDefaultAsync(r => r.BookingId == bookingId, ct);

    public async Task<IReadOnlyList<Review>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct = default) =>
        await _db.Reviews
            .Include(r => r.Guest)
            .Where(r => r.PropertyId == propertyId)
            .OrderByDescending(r => r.CreatedOnUtc)
            .ToListAsync(ct);

    public async Task<bool> ExistsForBookingAsync(Guid bookingId, CancellationToken ct = default) =>
        await _db.Reviews.AnyAsync(r => r.BookingId == bookingId, ct);

    public void Add(Review review) => _db.Reviews.Add(review);
}
