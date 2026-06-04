namespace HotelBooking.Application.Abstractions.Payment;

/// <summary>
/// Abstraction over payment gateway.
/// Infrastructure currently has MockPaymentGateway.
/// TODO: Implement StripePaymentGateway in Infrastructure.Services.Payment.
/// </summary>
public interface IPaymentGateway
{
    Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken ct = default);
    Task<RefundResult> RefundPaymentAsync(string externalPaymentId, decimal amount, CancellationToken ct = default);
}

public sealed record PaymentRequest(
    Guid BookingId,
    decimal Amount,
    string Currency,
    string? PaymentMethodToken);

public sealed record PaymentResult(
    bool IsSuccess,
    string? ExternalPaymentId,
    string? ErrorMessage);

public sealed record RefundResult(
    bool IsSuccess,
    string? ErrorMessage);
