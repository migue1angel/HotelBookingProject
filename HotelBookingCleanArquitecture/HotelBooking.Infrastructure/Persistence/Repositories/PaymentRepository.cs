using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _db;

    public PaymentRepository(ApplicationDbContext db) => _db = db;

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Payment?> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default) =>
        await _db.Payments.FirstOrDefaultAsync(p => p.BookingId == bookingId, ct);

    public void Add(Payment payment) => _db.Payments.Add(payment);
    public void Update(Payment payment) => _db.Payments.Update(payment);
}
