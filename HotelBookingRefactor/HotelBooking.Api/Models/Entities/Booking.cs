using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models;

public class Booking
{
    public Guid Id { get; private set; }
    public Guid GuestId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public int GuestCount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public BookingStatus Status { get;  set; }
    public string? CancellationReason { get;  set; }
    public DateTime? ConfirmedOnUtc { get; set; }
    public DateTime? CancelledOnUtc { get;  set; }
    public DateTime? CompletedOnUtc { get; set; }

    // Navigation
    public User Guest { get; private set; } = null!;
    public Room Room { get; private set; } = null!;
    public Payment? Payment { get; set; }
    public Review? Review { get; set; }

    public int NightCount => CheckOut.DayNumber - CheckIn.DayNumber;

    public Booking(
        Guid guestId,
        Guid roomId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        decimal totalAmount
    )
    {
        Id = Guid.NewGuid();
        GuestId = guestId;
        RoomId = roomId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        GuestCount = guestCount;
        TotalAmount = totalAmount;
        Status = BookingStatus.Pending;
    }

    public void Confirm()
    {
        Status = BookingStatus.Confirmed;
        ConfirmedOnUtc = DateTime.UtcNow;
    }

    private Booking(){ }
}