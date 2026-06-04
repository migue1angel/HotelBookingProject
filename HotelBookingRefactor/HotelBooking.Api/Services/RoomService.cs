using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Room;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class RoomService(AppDbContext dbContext) : IRoomService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Result<Guid>> CreateAsync(Guid propertyId, CreateRoomDto createRoomDto, CancellationToken ct)
    {
        if (createRoomDto.HostId == null || createRoomDto.HostId == Guid.Empty)
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createRoomDto.HostId), "Host ID is required and must be a valid GUID."));
        }

        if (string.IsNullOrWhiteSpace(createRoomDto.Name))
        {
            return Result.Failure<Guid>(RoomErrors.InvalidName);
        }

        if (string.IsNullOrWhiteSpace(createRoomDto.Description))
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createRoomDto.Description), "Room description is required."));
        }

        if (createRoomDto.MaxGuests < 1 || createRoomDto.MaxGuests > 20)
        {
            return Result.Failure<Guid>(RoomErrors.InvalidMaxGuests);
        }

        if (createRoomDto.PricePerNight <= 0 || createRoomDto.PricePerNight >= 100000)
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createRoomDto.PricePerNight), "Price per night must be greater than 0 and less than 100000."));
        }

        var property = await _dbContext.Properties.FirstOrDefaultAsync(p => p.Id == propertyId, ct);
        if (property is null)
        {
            return Result.Failure<Guid>(PropertyErrors.NotFound);
        }

        if (property.HostId != createRoomDto.HostId.Value)
        {
            return Result.Failure<Guid>(PropertyErrors.NotOwnedByUser);
        }

        var hostExists = await _dbContext.Users.AnyAsync(user => user.Id == createRoomDto.HostId.Value, ct);
        if (!hostExists)
        {
            return Result.Failure<Guid>(UserErrors.NotFound);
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

        return Result.Success(room.Id);
    }
}