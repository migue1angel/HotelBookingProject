using HotelBooking.Application.Abstractions.Payment;
using Microsoft.Extensions.Logging;

namespace HotelBooking.Infrastructure.Services.Payment;

/// <summary>
/// Mock payment gateway for development and testing.
/// Always succeeds unless amount > 9999 (simulates decline).
///
/// TODO: Replace with StripePaymentGateway implementing IPaymentGateway.
/// Reference: https://stripe.com/docs/api/charges
/// </summary>
public sealed class MockPaymentGateway : IPaymentGateway
{
    private readonly ILogger<MockPaymentGateway> _logger;

    public MockPaymentGateway(ILogger<MockPaymentGateway> logger) => _logger = logger;

    public Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Mock payment processing: BookingId={BookingId}, Amount={Amount} {Currency}",
            request.BookingId, request.Amount, request.Currency);

        // Simulate decline for amounts > 9999
        if (request.Amount > 9999)
        {
            return Task.FromResult(new PaymentResult(false, null, "Card declined: amount exceeds limit."));
        }

        var externalId = $"mock_pay_{Guid.NewGuid():N}";
        return Task.FromResult(new PaymentResult(true, externalId, null));
    }

    public Task<RefundResult> RefundPaymentAsync(string externalPaymentId, decimal amount, CancellationToken ct = default)
    {
        _logger.LogInformation("Mock refund: ExternalId={ExternalId}, Amount={Amount}", externalPaymentId, amount);
        return Task.FromResult(new RefundResult(true, null));
    }
}
