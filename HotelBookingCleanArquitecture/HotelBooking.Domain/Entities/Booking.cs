using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Aggregate root: Booking.
/// Central aggregate of the system. Enforces all booking lifecycle rules.
/// State machine: Pending → Confirmed → Completed
///                         → Cancelled
///                Pending → Rejected (by host)
/// </summary>
public sealed class Booking : AuditableEntity
{
    private Booking(
        Guid id,
        Guid guestId,
        Guid roomId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        Money totalAmount) : base(id)
    {
        GuestId = guestId;
        RoomId = roomId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        GuestCount = guestCount;
        TotalAmount = totalAmount;
        Status = BookingStatus.Pending;
    }

    private Booking() { }

    public Guid GuestId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public int GuestCount { get; private set; }
    public Money TotalAmount { get; private set; } = null!;
    public BookingStatus Status { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime? ConfirmedOnUtc { get; private set; }
    public DateTime? CancelledOnUtc { get; private set; }
    public DateTime? CompletedOnUtc { get; private set; }

    // Navigation
    public User Guest { get; private set; } = null!;
    public Room Room { get; private set; } = null!;
    public Payment? Payment { get; private set; }
    public Review? Review { get; private set; }

    public int NightCount => CheckOut.DayNumber - CheckIn.DayNumber;

    public static Result<Booking> Create(
        Guid guestId,
        Room room,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount)
    {
        if (checkIn >= checkOut)
            return Result.Failure<Booking>(BookingErrors.InvalidDateRange);

        if (checkIn < DateOnly.FromDateTime(DateTime.UtcNow))
            return Result.Failure<Booking>(BookingErrors.CheckInInPast);

        if (guestCount < 1)
            return Result.Failure<Booking>(BookingErrors.InvalidGuestCount);

        if (guestCount > room.MaxGuests)
            return Result.Failure<Booking>(BookingErrors.GuestCountExceedsCapacity);

        if (!room.IsAvailableFor(checkIn, checkOut))
            return Result.Failure<Booking>(BookingErrors.RoomNotAvailable);

        var nights = checkOut.DayNumber - checkIn.DayNumber;
        var totalAmount = Money.Of(room.PricePerNight.Amount * nights, room.PricePerNight.Currency);

        var booking = new Booking(Guid.NewGuid(), guestId, room.Id, checkIn, checkOut, guestCount, totalAmount);

        booking.RaiseDomainEvent(new BookingCreatedDomainEvent(
            Guid.NewGuid(), DateTime.UtcNow, booking.Id, guestId, room.Id, totalAmount.Amount));

        return booking;
    }

    public Result Confirm()
    {
        if (Status != BookingStatus.Pending)
            return Result.Failure(BookingErrors.CannotConfirmNonPending);

        Status = BookingStatus.Confirmed;
        ConfirmedOnUtc = DateTime.UtcNow;

        RaiseDomainEvent(new BookingConfirmedDomainEvent(Guid.NewGuid(), DateTime.UtcNow, Id, GuestId));

        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status is BookingStatus.Completed or BookingStatus.Cancelled or BookingStatus.Rejected)
            return Result.Failure(BookingErrors.CannotCancelInCurrentStatus);

        Status = BookingStatus.Cancelled;
        CancellationReason = reason;
        CancelledOnUtc = DateTime.UtcNow;

        RaiseDomainEvent(new BookingCancelledDomainEvent(Guid.NewGuid(), DateTime.UtcNow, Id, GuestId));

        return Result.Success();
    }

    public Result Complete()
    {
        if (Status != BookingStatus.Confirmed)
            return Result.Failure(BookingErrors.CannotCompleteNonConfirmed);

        Status = BookingStatus.Completed;
        CompletedOnUtc = DateTime.UtcNow;

        return Result.Success();
    }

    public Result Reject(string reason)
    {
        if (Status != BookingStatus.Pending)
            return Result.Failure(BookingErrors.CannotRejectNonPending);

        Status = BookingStatus.Rejected;
        CancellationReason = reason;

        return Result.Success();
    }
}
