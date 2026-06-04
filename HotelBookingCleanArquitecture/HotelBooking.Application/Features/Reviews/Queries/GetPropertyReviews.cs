using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Reviews.Queries;

public sealed record GetPropertyReviewsQuery(Guid PropertyId) : IQuery<IReadOnlyList<ReviewResponse>>;

public sealed record ReviewResponse(
    Guid Id,
    string GuestName,
    string? GuestPictureUrl,
    int Rating,
    string Comment,
    string? HostResponse,
    DateTime CreatedOnUtc);

public sealed class GetPropertyReviewsQueryHandler : IQueryHandler<GetPropertyReviewsQuery, IReadOnlyList<ReviewResponse>>
{
    private readonly IPropertyRepository _properties;
    private readonly IReviewRepository _reviews;

    public GetPropertyReviewsQueryHandler(IPropertyRepository properties, IReviewRepository reviews)
    {
        _properties = properties;
        _reviews = reviews;
    }

    public async Task<Result<IReadOnlyList<ReviewResponse>>> Handle(GetPropertyReviewsQuery query, CancellationToken ct)
    {
        var property = await _properties.GetByIdAsync(query.PropertyId, ct);
        if (property is null)
            return Result.Failure<IReadOnlyList<ReviewResponse>>(PropertyErrors.NotFound);

        var reviews = await _reviews.GetByPropertyIdAsync(query.PropertyId, ct);

        var response = reviews.Select(r => new ReviewResponse(
            r.Id,
            r.Guest.FullName,
            r.Guest.ProfilePictureUrl,
            r.Rating,
            r.Comment,
            r.HostResponse,
            r.CreatedOnUtc)).ToList();

        return response;
    }
}
