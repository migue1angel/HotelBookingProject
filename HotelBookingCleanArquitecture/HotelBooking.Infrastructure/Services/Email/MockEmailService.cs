using HotelBooking.Application.Abstractions.Email;
using Microsoft.Extensions.Logging;

namespace HotelBooking.Infrastructure.Services.Email;

/// <summary>
/// Mock email service — logs instead of sending.
/// TODO: Implement using SendGrid or SMTP (SmtpClient / MailKit).
/// Inject IOptions&lt;EmailSettings&gt; with SMTP config from appsettings.
/// </summary>
public sealed class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger) => _logger = logger;

    public Task SendBookingConfirmationAsync(string toEmail, string guestName, Guid bookingId, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL] Booking confirmation to {Email} for BookingId={BookingId}", toEmail, bookingId);
        return Task.CompletedTask;
    }

    public Task SendBookingCancellationAsync(string toEmail, string guestName, Guid bookingId, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL] Booking cancellation to {Email} for BookingId={BookingId}", toEmail, bookingId);
        return Task.CompletedTask;
    }

    public Task SendWelcomeEmailAsync(string toEmail, string firstName, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL] Welcome email to {Email} for {FirstName}", toEmail, firstName);
        return Task.CompletedTask;
    }
}
