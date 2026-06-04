using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models;

public class Payment
{
    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? ExternalPaymentId { get; private set; }
    public DateTime? ProcessedOnUtc { get; private set; }
    public string? FailureReason { get; private set; }

    // Navigation
    public Booking Booking { get; private set; } = null!;

    public Payment(
        Guid bookingId,
        decimal amount,
        PaymentStatus status)
    {
        Id = Guid.NewGuid();
        BookingId = bookingId;
        Amount = amount;
        Status = status;
    }   

    public void MarkAsSucceeded(string externalPaymentId)
    {
        Status = PaymentStatus.Succeeded;
        ExternalPaymentId = externalPaymentId;
        ProcessedOnUtc = DateTime.UtcNow;
        FailureReason = null;
    }

    public void MarkAsFailed(string failureReason)
    {
        Status = PaymentStatus.Failed;
        FailureReason = failureReason;
        ProcessedOnUtc = DateTime.UtcNow;
    }

    private Payment(){}
}