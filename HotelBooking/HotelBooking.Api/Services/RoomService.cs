using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Room;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class RoomService(AppDbContext dbContext) : IRoomService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Guid> CreateAsync(Guid propertyId, CreateRoomDto createRoomDto, CancellationToken ct)
    {
        if (createRoomDto.HostId == null || createRoomDto.HostId == Guid.Empty)
        {
            throw new InvalidOperationException("Host ID is required and must be a valid GUID.");
        }

        if (string.IsNullOrWhiteSpace(createRoomDto.Name))
        {
            throw new InvalidOperationException("Room name is required.");
        }

        if (string.IsNullOrWhiteSpace(createRoomDto.Description))
        {
            throw new InvalidOperationException("Room description is required.");
        }

        if (createRoomDto.MaxGuests < 1 || createRoomDto.MaxGuests > 20)
        {
            throw new InvalidOperationException("Max guests must be between 1 and 20.");
        }

        if (createRoomDto.PricePerNight <= 0 || createRoomDto.PricePerNight >= 100000)
        {
            throw new InvalidOperationException("Price per night must be greater than 0 and less than 100000.");
        }

        var property = await _dbContext.Properties.FirstOrDefaultAsync(p => p.Id == propertyId, ct);
        if (property is null)
        {
            throw new KeyNotFoundException($"The property with ID '{propertyId}' does not exist.");
        }

        if (property.HostId != createRoomDto.HostId.Value)
        {
            throw new UnauthorizedAccessException("You do not own this property.");
        }

        var hostExists = await _dbContext.Users.AnyAsync(user => user.Id == createRoomDto.HostId.Value, ct);
        if (!hostExists)
        {
            throw new KeyNotFoundException("Host was not found.");
        }

        var room = new Room(
            propertyId,
            createRoomDto.Name.Trim(),
            createRoomDto.Description.Trim(),
            createRoomDto.MaxGuests,
            createRoomDto.PricePerNight,
            RoomStatus.Available);

        _dbContext.Rooms.Add(room);
        await _dbContext.SaveChangesAsync(ct);

        return room.Id;
    }
}