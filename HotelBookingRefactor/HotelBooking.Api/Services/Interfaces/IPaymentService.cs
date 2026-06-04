using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Payment;

namespace HotelBooking.Api.Services.Interfaces;

public interface IPaymentService
{
    Task<Result<ProcessPaymentResponseDto>> ProcessAsync(ProcessPaymentDto processPaymentDto, CancellationToken ct);
}