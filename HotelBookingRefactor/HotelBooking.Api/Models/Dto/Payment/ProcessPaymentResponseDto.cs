namespace HotelBooking.Api.Models.Dto.Payment;

public sealed record ProcessPaymentResponseDto(
    Guid PaymentId,
    string Status,
    string? ExternalPaymentId);