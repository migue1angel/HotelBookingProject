namespace HotelBooking.Api.Models.Dto.Booking;

public sealed record BookingDetailDto(
    Guid Id,
    Guid GuestId,
    Guid RoomId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int GuestCount,
    decimal TotalAmount,
    string Status,
    string? CancellationReason);

public sealed record BookingCreatedDto(
    Guid BookingId,
    decimal TotalAmount,
    string Currency);