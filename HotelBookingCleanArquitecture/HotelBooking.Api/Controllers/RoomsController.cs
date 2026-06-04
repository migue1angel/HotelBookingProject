using HotelBooking.Application.Features.Rooms.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/properties/{propertyId:guid}/rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly ISender _sender;

    public RoomsController(ISender sender) => _sender = sender;

    /// <summary>Add a room to a property. Only the property owner can do this.</summary>
    [HttpPost]
    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Create(Guid propertyId, [FromBody] CreateRoomCommand command, CancellationToken ct)
    {
        var requestingUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cmd = command with { PropertyId = propertyId, RequestingUserId = requestingUserId };

        var result = await _sender.Send(cmd, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Create), new { id = result.Value }, new { RoomId = result.Value })
            : BadRequest(new { result.Error.Code, result.Error.Description });
    }
}
