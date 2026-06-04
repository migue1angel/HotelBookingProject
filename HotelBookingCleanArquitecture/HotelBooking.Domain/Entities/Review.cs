using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Review can only be created after a booking is completed.
/// One review per booking — enforced at application layer via IReviewRepository.
/// </summary>
public sealed class Review : AuditableEntity
{
    private Review(
        Guid id,
        Guid bookingId,
        Guid propertyId,
        Guid guestId,
        int rating,
        string comment) : base(id)
    {
        BookingId = bookingId;
        PropertyId = propertyId;
        GuestId = guestId;
        Rating = rating;
        Comment = comment;
    }

    private Review() { }

    public Guid BookingId { get; private set; }
    public Guid PropertyId { get; private set; }
    public Guid GuestId { get; private set; }
    public int Rating { get; private set; }       // 1-5
    public string Comment { get; private set; } = default!;
    public string? HostResponse { get; private set; }
    public DateTime? HostResponseOnUtc { get; private set; }

    // Navigation
    public Booking Booking { get; private set; } = default!;
    public Property Property { get; private set; } = default!;
    public User Guest { get; private set; } = default!;

    public static Result<Review> Create(
        Guid bookingId,
        Guid propertyId,
        Guid guestId,
        int rating,
        string comment)
    {
        if (rating < 1 || rating > 5)
            return Result.Failure<Review>(ReviewErrors.InvalidRating);

        if (string.IsNullOrWhiteSpace(comment) || comment.Length < 10)
            return Result.Failure<Review>(ReviewErrors.CommentTooShort);

        var review = new Review(Guid.NewGuid(), bookingId, propertyId, guestId, rating, comment.Trim());

        review.RaiseDomainEvent(new ReviewCreatedDomainEvent(
            Guid.NewGuid(), DateTime.UtcNow, review.Id, propertyId, guestId, rating));

        return review;
    }

    public Result AddHostResponse(string response, Guid hostId)
    {
        if (string.IsNullOrWhiteSpace(response))
            return Result.Failure(ReviewErrors.InvalidHostResponse);

        if (HostResponse is not null)
            return Result.Failure(ReviewErrors.HostResponseAlreadyExists);

        HostResponse = response.Trim();
        HostResponseOnUtc = DateTime.UtcNow;

        return Result.Success();
    }
}
