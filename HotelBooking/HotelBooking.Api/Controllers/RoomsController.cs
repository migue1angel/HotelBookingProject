using HotelBooking.Api.Models.Dto.Room;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/properties/{propertyId:guid}/rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid propertyId, [FromBody] CreateRoomDto createRoomDto, CancellationToken ct)
    {
        var roomId = await _roomService.CreateAsync(propertyId, createRoomDto, ct);
        return Created($"/api/properties/{propertyId}/rooms/{roomId}", new { roomId });
    }
}