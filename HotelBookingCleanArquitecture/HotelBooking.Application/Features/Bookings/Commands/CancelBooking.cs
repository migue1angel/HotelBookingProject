using FluentValidation;
using HotelBooking.Application.Abstractions.Email;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Bookings.Commands;

public sealed record CancelBookingCommand(Guid BookingId, Guid RequestingUserId, string Reason) : ICommand;

public sealed class CancelBookingValidator : AbstractValidator<CancelBookingCommand>
{
    public CancelBookingValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class CancelBookingCommandHandler : ICommandHandler<CancelBookingCommand>
{
    private readonly IBookingRepository _bookings;
    private readonly IUserRepository _users;
    private readonly IEmailService _email;
    private readonly IUnitOfWork _uow;

    public CancelBookingCommandHandler(
        IBookingRepository bookings,
        IUserRepository users,
        IEmailService email,
        IUnitOfWork uow)
    {
        _bookings = bookings;
        _users = users;
        _email = email;
        _uow = uow;
    }

    public async Task<Result> Handle(CancelBookingCommand cmd, CancellationToken ct)
    {
        var booking = await _bookings.GetByIdAsync(cmd.BookingId, ct);
        if (booking is null)
            return Result.Failure(BookingErrors.NotFound);

        if (booking.GuestId != cmd.RequestingUserId)
            return Result.Failure(BookingErrors.NotAuthorized);

        var cancelResult = booking.Cancel(cmd.Reason);
        if (cancelResult.IsFailure)
            return cancelResult;

        _bookings.Update(booking);
        await _uow.SaveChangesAsync(ct);

        // TODO: Move to BookingCancelledDomainEvent handler
        var guest = await _users.GetByIdAsync(booking.GuestId, ct);
        if (guest is not null)
            _ = _email.SendBookingCancellationAsync(guest.Email.Value, guest.FullName, booking.Id, ct);

        return Result.Success();
    }
}
