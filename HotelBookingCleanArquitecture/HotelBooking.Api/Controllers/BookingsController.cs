using HotelBooking.Application.Features.Bookings.Commands;
using HotelBooking.Application.Features.Bookings.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public sealed class BookingsController : ControllerBase
{
    private readonly ISender _sender;

    public BookingsController(ISender sender) => _sender = sender;

    /// <summary>Create a new booking for a room.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingCommand command, CancellationToken ct)
    {
        var guestId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cmd = command with { GuestId = guestId };

        var result = await _sender.Send(cmd, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.BookingId }, result.Value)
            : BadRequest(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Get booking details. Accessible by guest or property host.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var requestingUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _sender.Send(new GetBookingByIdQuery(id, requestingUserId), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Cancel a booking. Only the guest who created it can cancel.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelBookingRequest request, CancellationToken ct)
    {
        var requestingUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cmd = new CancelBookingCommand(id, requestingUserId, request.Reason);

        var result = await _sender.Send(cmd, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { result.Error.Code, result.Error.Description });
    }
}

public sealed record CancelBookingRequest(string Reason);
