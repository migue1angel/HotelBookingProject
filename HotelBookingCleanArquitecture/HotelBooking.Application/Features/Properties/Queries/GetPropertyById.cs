using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Properties.Queries;

// ─── Query ───
public sealed record GetPropertyByIdQuery(Guid PropertyId) : IQuery<PropertyDetailResponse>;

// ─── Response DTO ───
public sealed record PropertyDetailResponse(
    Guid Id,
    string Name,
    string Description,
    string Type,
    string Status,
    string? MainImageUrl,
    decimal? AverageRating,
    int TotalReviews,
    AddressDto Address,
    HostDto Host,
    IReadOnlyList<RoomSummaryDto> Rooms);

public sealed record AddressDto(string Street, string City, string State, string Country, string ZipCode);
public sealed record HostDto(Guid Id, string FullName, string? ProfilePictureUrl);
public sealed record RoomSummaryDto(Guid Id, string Name, int MaxGuests, decimal PricePerNight, string Currency, string Status);

// ─── Handler ───
public sealed class GetPropertyByIdQueryHandler : IQueryHandler<GetPropertyByIdQuery, PropertyDetailResponse>
{
    private readonly IPropertyRepository _properties;

    public GetPropertyByIdQueryHandler(IPropertyRepository properties)
    {
        _properties = properties;
    }

    public async Task<Result<PropertyDetailResponse>> Handle(GetPropertyByIdQuery query, CancellationToken ct)
    {
        var property = await _properties.GetByIdWithRoomsAsync(query.PropertyId, ct);

        if (property is null)
            return Result.Failure<PropertyDetailResponse>(PropertyErrors.NotFound);

        return MapToResponse(property);
    }

    private static PropertyDetailResponse MapToResponse(Property p) => new(
        p.Id,
        p.Name,
        p.Description,
        p.Type.ToString(),
        p.Status.ToString(),
        p.MainImageUrl,
        p.AverageRating,
        p.TotalReviews,
        new AddressDto(p.Address.Street, p.Address.City, p.Address.State, p.Address.Country, p.Address.ZipCode),
        new HostDto(p.Host.Id, p.Host.FullName, p.Host.ProfilePictureUrl),
        p.Rooms.Select(r => new RoomSummaryDto(
            r.Id, r.Name, r.MaxGuests, r.PricePerNight.Amount, r.PricePerNight.Currency, r.Status.ToString()
        )).ToList()
    );
}
