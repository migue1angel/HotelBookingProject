using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Bookings.Commands;

public sealed record CreateBookingCommand(
    Guid GuestId,
    Guid RoomId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int GuestCount) : ICommand<CreateBookingResponse>;

public sealed record CreateBookingResponse(Guid BookingId, decimal TotalAmount, string Currency);

public sealed class CreateBookingValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty();
        RuleFor(x => x.GuestId).NotEmpty();
        RuleFor(x => x.CheckIn).NotEmpty();
        RuleFor(x => x.CheckOut).NotEmpty().GreaterThan(x => x.CheckIn);
        RuleFor(x => x.GuestCount).GreaterThan(0);
    }
}

public sealed class CreateBookingCommandHandler : ICommandHandler<CreateBookingCommand, CreateBookingResponse>
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public CreateBookingCommandHandler(IRoomRepository rooms, IBookingRepository bookings, IUserRepository users,IUnitOfWork uow)
    {
        _rooms = rooms;
        _bookings = bookings;
        _uow = uow;
        _users = users; 
    }

    public async Task<Result<CreateBookingResponse>> Handle(CreateBookingCommand cmd, CancellationToken ct)
    {
        var room = await _rooms.GetByIdWithBookingsAsync(cmd.RoomId, ct);
        if (room is null)
            return Result.Failure<CreateBookingResponse>(RoomErrors.NotFound);

        var bookingResult = Booking.Create(cmd.GuestId, room, cmd.CheckIn, cmd.CheckOut, cmd.GuestCount);
        if (bookingResult.IsFailure)
            return Result.Failure<CreateBookingResponse>(bookingResult.Error);
        
        _bookings.Add(bookingResult.Value);
        await _uow.SaveChangesAsync(ct);

        return new CreateBookingResponse(
            bookingResult.Value.Id,
            bookingResult.Value.TotalAmount.Amount,
            bookingResult.Value.TotalAmount.Currency);
    }
}
