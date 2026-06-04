using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Room belongs to a Property.
/// Contains pricing and capacity business rules.
/// </summary>
public sealed class Room : AuditableEntity
{
    private Room(
        Guid id,
        Guid propertyId,
        string name,
        string description,
        int maxGuests,
        Money pricePerNight) : base(id)
    {
        PropertyId = propertyId;
        Name = name;
        Description = description;
        MaxGuests = maxGuests;
        PricePerNight = pricePerNight;
        Status = RoomStatus.Available;
    }

    private Room() { }

    public Guid PropertyId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = default!;
    public int MaxGuests { get; private set; }
    public Money PricePerNight { get; private set; } = default!;
    public RoomStatus Status { get; private set; }

    // Navigation
    public Property Property { get; private set; } = default!;
    public ICollection<Booking> Bookings { get; private set; } = [];

    public static Result<Room> Create(
        Guid propertyId,
        string name,
        string description,
        int maxGuests,
        Money pricePerNight)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Room>(RoomErrors.InvalidName);

        if (maxGuests < 1 || maxGuests > 20)
            return Result.Failure<Room>(RoomErrors.InvalidMaxGuests);

        return new Room(Guid.NewGuid(), propertyId, name.Trim(), description.Trim(), maxGuests, pricePerNight);
    }

    /// <summary>
    /// Core availability business rule: checks existing bookings for overlap.
    /// </summary>
    public bool IsAvailableFor(DateOnly checkIn, DateOnly checkOut)
    {
        if (Status != RoomStatus.Available)
            return false;

        return !Bookings.Any(b =>
            b.Status is not (BookingStatus.Cancelled or BookingStatus.Rejected) &&
            b.CheckIn < checkOut &&
            b.CheckOut > checkIn);
    }

    public Result Update(string name, string description, int maxGuests, Money pricePerNight)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(RoomErrors.InvalidName);

        if (maxGuests < 1)
            return Result.Failure(RoomErrors.InvalidMaxGuests);

        Name = name.Trim();
        Description = description.Trim();
        MaxGuests = maxGuests;
        PricePerNight = pricePerNight;

        return Result.Success();
    }

    public void SetStatus(RoomStatus status) => Status = status;
}
