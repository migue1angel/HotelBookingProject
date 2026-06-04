namespace HotelBooking.Api.Models.Dto.Review;

public sealed record ReviewDto(
    Guid Id,
    Guid BookingId,
    Guid PropertyId,
    Guid GuestId,
    int Rating,
    string Comment,
    string? HostResponse,
    DateTime? HostResponseOnUtc);