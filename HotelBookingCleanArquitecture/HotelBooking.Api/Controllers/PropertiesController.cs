using HotelBooking.Application.Features.Properties.Commands;
using HotelBooking.Application.Features.Properties.Queries;
using HotelBooking.Application.Features.Reviews.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/properties")]
public sealed class PropertiesController : ControllerBase
{
    private readonly ISender _sender;

    public PropertiesController(ISender sender) => _sender = sender;

    /// <summary>Search properties by location, dates, guests.</summary>
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchPropertiesQuery query, CancellationToken ct)
    {
        var result = await _sender.Send(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Get full property details including rooms.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetPropertyByIdQuery(id), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Create a new property. Requires Host role.</summary>
    [HttpPost]
    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Create([FromBody] CreatePropertyCommand command, CancellationToken ct)
    {
        // Override HostId from JWT claims (security: don't trust client-provided hostId)
        var hostId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cmd = command with { HostId = hostId };

        var result = await _sender.Send(cmd, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { PropertyId = result.Value })
            : BadRequest(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Get all reviews for a property.</summary>
    [HttpGet("{id:guid}/reviews")]
    public async Task<IActionResult> GetReviews(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetPropertyReviewsQuery(id), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { result.Error.Code, result.Error.Description });
    }
}
