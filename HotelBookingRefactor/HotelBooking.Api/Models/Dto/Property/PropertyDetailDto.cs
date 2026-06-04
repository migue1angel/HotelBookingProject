namespace HotelBooking.Api.Models.Dto;

public sealed record PropertyDetailDto(
    Guid Id,
    string Name,
    string Description,
    string Type,
    string Status,
    string? MainImageUrl,
    double? AverageRating,
    int TotalReviews,
    string Address,
    HostDto Host,
    IReadOnlyList<RoomSummaryDto> Rooms);

public sealed record HostDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? ProfilePictureUrl);

public sealed record RoomSummaryDto(
    Guid Id,
    string Name,
    int MaxGuests,
    decimal PricePerNight,
    string Status);
