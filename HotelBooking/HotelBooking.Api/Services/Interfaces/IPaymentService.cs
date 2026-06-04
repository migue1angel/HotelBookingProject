using HotelBooking.Api.Models.Dto.Payment;

namespace HotelBooking.Api.Services.Interfaces;

public interface IPaymentService
{
    Task<ProcessPaymentResponseDto> ProcessAsync(ProcessPaymentDto processPaymentDto, CancellationToken ct);
}