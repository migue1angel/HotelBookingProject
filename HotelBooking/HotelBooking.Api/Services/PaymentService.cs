using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Payment;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class PaymentService(AppDbContext dbContext) : IPaymentService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<ProcessPaymentResponseDto> ProcessAsync(ProcessPaymentDto processPaymentDto, CancellationToken ct)
    {
        if (processPaymentDto.GuestId == null || processPaymentDto.GuestId == Guid.Empty)
        {
            throw new InvalidOperationException("Guest ID is required and must be a valid GUID.");
        }

        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == processPaymentDto.BookingId, ct);
        if (booking is null)
        {
            throw new KeyNotFoundException("Booking was not found.");
        }

        if (booking.GuestId != processPaymentDto.GuestId.Value)
        {
            throw new UnauthorizedAccessException("You are not authorized to perform this action.");
        }

        if (booking.Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException("Only pending bookings can be confirmed.");
        }

        var existingPayment = await _dbContext.Payments.FirstOrDefaultAsync(p => p.BookingId == booking.Id, ct);
        if (existingPayment is not null)
        {
            throw new InvalidOperationException("Only pending payments can be processed.");
        }

        var payment = Payment.Create(booking.Id, booking.TotalAmount);
        _dbContext.Payments.Add(payment);

        payment.MarkAsSucceeded(processPaymentDto.PaymentMethodToken ?? payment.Id.ToString());
        booking.Confirm();

        await _dbContext.SaveChangesAsync(ct);

        return new ProcessPaymentResponseDto(payment.Id, payment.Status.ToString(), payment.ExternalPaymentId);
    }
}