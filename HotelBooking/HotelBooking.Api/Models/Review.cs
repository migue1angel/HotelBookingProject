namespace HotelBooking.Api.Models;

public class Review
{
    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid PropertyId { get; private set; }
    public Guid GuestId { get; private set; }
    public int Rating { get; private set; }       // 1-5
    public string Comment { get; private set; } = null!;
    public string? HostResponse { get; private set; }
    public DateTime? HostResponseOnUtc { get; private set; }

    // Navigation
    public Booking Booking { get; private set; } = null!;
    public Property Property { get; private set; } = null!;
    public User Guest { get; private set; } = null!;

    public Review(
        Guid propertyId,
        Guid bookingId,
        Guid guestId,
        int rating,
        string comment)
        
    {
        Id = Guid.NewGuid();
        BookingId = bookingId;
        PropertyId = propertyId;
        GuestId = guestId;
        Rating = rating;
        Comment = comment;
    }
    
    private Review() { }
}