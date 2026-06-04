using HotelBooking.Api.Models.Dto.Room;
using HotelBooking.Api.Models.Errors;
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
        var result = await _roomService.CreateAsync(propertyId, createRoomDto, ct);
        return result.IsSuccess
            ? Created($"/api/properties/{propertyId}/rooms/{result.Value}", new { roomId = result.Value })
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == UserErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == PropertyErrors.NotOwnedByUser.Code => Unauthorized(new { result.Error.Code, result.Error.Description }),
                var code when code.StartsWith("Validation.", StringComparison.Ordinal) => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }
}