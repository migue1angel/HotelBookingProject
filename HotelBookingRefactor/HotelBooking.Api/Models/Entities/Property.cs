using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models;

public class Property
{
    public Guid Id { get; private set; }
    public Guid HostId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public PropertyType Type { get; private set; }
    public string Address { get; private set; } = null!;
    public PropertyStatus Status { get; private set; }
    public string? MainImageUrl { get; private set; }
    public double? AverageRating { get; private set; }
    public int TotalReviews { get; private set; }

    // Navigation
    public User Host { get; private set; } = null!;
    public ICollection<Room> Rooms { get; private set; } = [];
    public ICollection<Review> Reviews { get; private set; } = [];

    public Property(
        Guid hostId,
        string name,
        string description,
        PropertyType type,
        string address,
        PropertyStatus status,
        string? mainImageUrl)
    {
        Id = Guid.NewGuid();
        HostId = hostId;
        Name = name;
        Description = description;
        Type = type;
        Address = address;
        Status = status;
        MainImageUrl = mainImageUrl;
        AverageRating = null;
        TotalReviews = 0;
    }

    public void UpdateRating(int rating)
    {
        var totalRating = (AverageRating ?? 0) * TotalReviews;
        TotalReviews++;
        AverageRating = (totalRating + rating) / TotalReviews;
    }


    private Property(){}
    
}