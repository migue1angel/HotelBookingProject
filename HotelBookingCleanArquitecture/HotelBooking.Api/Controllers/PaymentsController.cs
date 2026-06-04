using HotelBooking.Application.Features.Payments.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public sealed class PaymentsController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentsController(ISender sender) => _sender = sender;

    /// <summary>
    /// Process payment for a booking.
    /// In production: PaymentMethodToken comes from Stripe.js on the frontend.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Process([FromBody] ProcessPaymentRequest request, CancellationToken ct)
    {
        var requestingUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cmd = new ProcessPaymentCommand(request.BookingId, requestingUserId, request.PaymentMethodToken);

        var result = await _sender.Send(cmd, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { result.Error.Code, result.Error.Description });
    }
}

public sealed record ProcessPaymentRequest(Guid BookingId, string? PaymentMethodToken);
