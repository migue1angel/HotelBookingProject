using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Aggregate root: Property.
/// A property is owned by a Host and contains Rooms.
/// Business rules are enforced here, not in the Application layer.
/// </summary>
public sealed class Property : AuditableEntity
{
    private Property(
        Guid id,
        Guid hostId,
        string name,
        string description,
        PropertyType type,
        Address address) : base(id)
    {
        HostId = hostId;
        Name = name;
        Description = description;
        Type = type;
        Address = address;
        Status = PropertyStatus.Draft;
    }

    private Property() { }

    public Guid HostId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public PropertyType Type { get; private set; }
    public Address Address { get; private set; } = default!;
    public PropertyStatus Status { get; private set; }
    public string? MainImageUrl { get; private set; }
    public decimal? AverageRating { get; private set; }
    public int TotalReviews { get; private set; }

    // Navigation
    public User Host { get; private set; } = default!;
    public ICollection<Room> Rooms { get; private set; } = [];
    public ICollection<Review> Reviews { get; private set; } = [];

    public static Result<Property> Create(
        Guid hostId,
        string name,
        string description,
        PropertyType type,
        Address address)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Property>(PropertyErrors.InvalidName);

        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure<Property>(PropertyErrors.InvalidDescription);

        if (description.Length < 50)
            return Result.Failure<Property>(PropertyErrors.DescriptionTooShort);

        var property = new Property(Guid.NewGuid(), hostId, name.Trim(), description.Trim(), type, address);

        property.RaiseDomainEvent(new PropertyCreatedDomainEvent(Guid.NewGuid(), DateTime.UtcNow, property.Id, hostId));

        return property;
    }

    public Result Activate()
    {
        if (!Rooms.Any())
            return Result.Failure(PropertyErrors.NoRoomsToActivate);

        Status = PropertyStatus.Active;
        return Result.Success();
    }

    public void Deactivate() => Status = PropertyStatus.Inactive;

    public Result Update(string name, string description, PropertyType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(PropertyErrors.InvalidName);

        Name = name.Trim();
        Description = description.Trim();
        Type = type;

        return Result.Success();
    }

    /// <summary>
    /// Called after a new review is added. Recalculates average rating.
    /// TODO: Consider moving this to a domain event handler if review volume grows.
    /// </summary>
    public void UpdateRating(decimal newRating)
    {
        TotalReviews++;
        AverageRating = AverageRating.HasValue
            ? ((AverageRating.Value * (TotalReviews - 1)) + newRating) / TotalReviews
            : newRating;
    }

    public void SetMainImage(string url) => MainImageUrl = url;

    public bool IsOwnedBy(Guid userId) => HostId == userId;
}
