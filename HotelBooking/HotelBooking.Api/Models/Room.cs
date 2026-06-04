using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models;

public class Room
{
    public Guid Id { get; private set; }
    public Guid PropertyId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public int MaxGuests { get; private set; }
    public decimal PricePerNight { get; private set; } 
    public RoomStatus Status { get; private set; }

    public Property Property { get; private set; } = null!;


    public Room(
        Guid propertyId,
        string name,
        string description,
        int maxGuests,
        decimal pricePerNight,
        RoomStatus status
        )
    {
        Id = Guid.NewGuid();
        PropertyId = propertyId;
        Name = name;
        Description = description;
        MaxGuests = maxGuests;
        PricePerNight = pricePerNight;
        Status = status;
    }
    private Room() { }
}