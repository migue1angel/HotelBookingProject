namespace HotelBooking.Application.Abstractions.Email;

/// <summary>
/// TODO: Implement this interface in Infrastructure using SendGrid or SMTP.
/// Hint: inject IOptions&lt;EmailSettings&gt; and use SmtpClient or HttpClient.
/// </summary>
public interface IEmailService
{
    Task SendBookingConfirmationAsync(string toEmail, string guestName, Guid bookingId, CancellationToken ct = default);
    Task SendBookingCancellationAsync(string toEmail, string guestName, Guid bookingId, CancellationToken ct = default);
    Task SendWelcomeEmailAsync(string toEmail, string firstName, CancellationToken ct = default);
}
