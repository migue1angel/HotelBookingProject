using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Booking;

namespace HotelBooking.Api.Services.Interfaces;

public interface IBookingService
{
    Task<Result<BookingCreatedDto>> CreateAsync(CreateBookingDto createBookingDto, CancellationToken ct);
    Task<Result<BookingDetailDto>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Result> CancelAsync(Guid id, CancelBookingDto cancelBookingDto, CancellationToken ct);
    Task<Result> CompleteAsync(Guid id, CancellationToken ct);
}