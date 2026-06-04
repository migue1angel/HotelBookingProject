using HotelBooking.Application.Abstractions.Email;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HotelBooking.Application.Features.Auth.Events;

/// <summary>
/// TODO: This handler is a skeleton for you to implement.
/// It should send a welcome email when a user registers.
/// Hint: the email data is already in the event (Email property).
/// You may need to fetch the user's FirstName from the repository.
/// </summary>
public sealed class UserRegisteredEventHandler : INotificationHandler<UserRegisteredDomainEvent>
{
    private readonly IUserRepository _users;
    private readonly IEmailService _email;
    private readonly ILogger<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(IUserRepository users, IEmailService email, ILogger<UserRegisteredEventHandler> logger)
    {
        _users = users;
        _email = email;
        _logger = logger;
    }

    public async Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        // TODO: Fetch user, send welcome email
        // var user = await _users.GetByIdAsync(notification.UserId, cancellationToken);
        // await _email.SendWelcomeEmailAsync(user.Email.Value, user.FirstName, cancellationToken);

        _logger.LogInformation("TODO: Send welcome email to {Email}", notification.Email);
        await Task.CompletedTask;
    }
}
