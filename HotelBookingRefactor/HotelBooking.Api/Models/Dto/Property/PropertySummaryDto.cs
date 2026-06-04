namespace HotelBooking.Api.Models.Dto;

public sealed record PropertySummaryDto(
    Guid Id,
    string Name,
    string Type,
    string Address,
    double? AverageRating,
    int TotalReviews,
    decimal? LowestPricePerNight,
    string? MainImageUrl);
