using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Payment;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class PaymentService(AppDbContext dbContext) : IPaymentService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Result<ProcessPaymentResponseDto>> ProcessAsync(ProcessPaymentDto processPaymentDto, CancellationToken ct)
    {
        if (processPaymentDto.GuestId == null || processPaymentDto.GuestId == Guid.Empty)
        {
            return Result.Failure<ProcessPaymentResponseDto>(Error.Validation(nameof(processPaymentDto.GuestId), "Guest ID is required and must be a valid GUID."));
        }

        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == processPaymentDto.BookingId, ct);
        if (booking is null)
        {
            return Result.Failure<ProcessPaymentResponseDto>(BookingErrors.NotFound);
        }

        if (booking.GuestId != processPaymentDto.GuestId.Value)
        {
            return Result.Failure<ProcessPaymentResponseDto>(BookingErrors.NotAuthorized);
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result.Failure<ProcessPaymentResponseDto>(PaymentErrors.CannotProcessNonPending);
        }

        var existingPayment = await _dbContext.Payments.FirstOrDefaultAsync(p => p.BookingId == booking.Id, ct);
        if (existingPayment is not null)
        {
            return Result.Failure<ProcessPaymentResponseDto>(PaymentErrors.CannotProcessNonPending);
        }

        var payment = new Payment(booking.Id, booking.TotalAmount, PaymentStatus.Pending);
        _dbContext.Payments.Add(payment);

        payment.MarkAsSucceeded(processPaymentDto.PaymentMethodToken ?? payment.Id.ToString());
        booking.Confirm();

        await _dbContext.SaveChangesAsync(ct);

        return Result.Success(new ProcessPaymentResponseDto(payment.Id, payment.Status.ToString(), payment.ExternalPaymentId));
    }
}