using HotelBooking.Api.Models.Dto.Booking;

namespace HotelBooking.Api.Services.Interfaces;

public interface IBookingService
{
    Task<BookingCreatedDto> CreateAsync(CreateBookingDto createBookingDto, CancellationToken ct);
    Task<BookingDetailDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task CancelAsync(Guid id, CancelBookingDto cancelBookingDto, CancellationToken ct);
    Task CompleteAsync(Guid id, CancellationToken ct);
}