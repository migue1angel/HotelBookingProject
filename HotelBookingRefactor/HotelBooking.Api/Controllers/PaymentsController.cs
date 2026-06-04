using HotelBooking.Api.Models.Dto.Payment;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<IActionResult> Process([FromBody] ProcessPaymentDto processPaymentDto, CancellationToken ct)
    {
        var result = await _paymentService.ProcessAsync(processPaymentDto, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.Code switch
            {
                var code when code == BookingErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == BookingErrors.NotAuthorized.Code => Unauthorized(new { result.Error.Code, result.Error.Description }),
                var code when code == PaymentErrors.CannotProcessNonPending.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code.StartsWith("Validation.", StringComparison.Ordinal) => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }
}