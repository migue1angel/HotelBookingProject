using HotelBooking.Api.Models.Dto.Room;

namespace HotelBooking.Api.Services.Interfaces;

public interface IRoomService
{
    Task<Guid> CreateAsync(Guid propertyId, CreateRoomDto createRoomDto, CancellationToken ct);
}