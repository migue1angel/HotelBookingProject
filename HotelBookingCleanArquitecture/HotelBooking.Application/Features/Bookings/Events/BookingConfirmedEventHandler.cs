using HotelBooking.Application.Abstractions.Email;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HotelBooking.Application.Features.Bookings.Events;

/// <summary>
/// Domain Event Handler: fires when a booking is confirmed (after payment).
/// Sends a confirmation email to the guest.
///
/// This is the CLEAN way to handle side effects:
/// - No coupling between payment logic and email sending
/// - Easily testable in isolation
/// - Easy to add more handlers for the same event (e.g., notify host)
///
/// TODO: Add a handler that also notifies the property host.
/// </summary>
public sealed class BookingConfirmedEventHandler : INotificationHandler<BookingConfirmedDomainEvent>
{
    private readonly IUserRepository _users;
    private readonly IEmailService _email;
    private readonly ILogger<BookingConfirmedEventHandler> _logger;

    public BookingConfirmedEventHandler(
        IUserRepository users,
        IEmailService email,
        ILogger<BookingConfirmedEventHandler> logger)
    {
        _users = users;
        _email = email;
        _logger = logger;
    }

    public async Task Handle(BookingConfirmedDomainEvent notification, CancellationToken cancellationToken)
    {
        var guest = await _users.GetByIdAsync(notification.GuestId, cancellationToken);

        if (guest is null)
        {
            _logger.LogWarning("BookingConfirmed event: guest {GuestId} not found", notification.GuestId);
            return;
        }

        await _email.SendBookingConfirmationAsync(
            guest.Email.Value,
            guest.FullName,
            notification.BookingId,
            cancellationToken);

        _logger.LogInformation("Confirmation email sent for BookingId={BookingId}", notification.BookingId);
    }
}
