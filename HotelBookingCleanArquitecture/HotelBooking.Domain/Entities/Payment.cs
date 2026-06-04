using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Payment entity. Linked 1-to-1 with a Booking.
/// ExternalPaymentId: ID returned by payment gateway (e.g., Stripe charge ID).
/// </summary>
public sealed class Payment : AuditableEntity
{
    private Payment(
        Guid id,
        Guid bookingId,
        Money amount) : base(id)
    {
        BookingId = bookingId;
        Amount = amount;
        Status = PaymentStatus.Pending;
    }

    private Payment() { }

    public Guid BookingId { get; private set; }
    public Money Amount { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string? ExternalPaymentId { get; private set; }
    public DateTime? ProcessedOnUtc { get; private set; }
    public string? FailureReason { get; private set; }

    // Navigation
    public Booking Booking { get; private set; } = default!;

    public static Payment Create(Guid bookingId, Money amount) =>
        new(Guid.NewGuid(), bookingId, amount);

    public Result MarkAsSucceeded(string externalPaymentId)
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure(PaymentErrors.CannotProcessNonPending);

        Status = PaymentStatus.Succeeded;
        ExternalPaymentId = externalPaymentId;
        ProcessedOnUtc = DateTime.UtcNow;

        RaiseDomainEvent(new PaymentSucceededDomainEvent(Guid.NewGuid(), DateTime.UtcNow, Id, BookingId, Amount.Amount));

        return Result.Success();
    }

    public Result MarkAsFailed(string reason)
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure(PaymentErrors.CannotProcessNonPending);

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        ProcessedOnUtc = DateTime.UtcNow;

        return Result.Success();
    }

    public Result Refund()
    {
        if (Status != PaymentStatus.Succeeded)
            return Result.Failure(PaymentErrors.CannotRefundNonSucceeded);

        Status = PaymentStatus.Refunded;

        return Result.Success();
    }
}
