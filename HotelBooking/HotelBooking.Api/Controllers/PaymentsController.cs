using HotelBooking.Api.Models.Dto.Payment;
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
        var payment = await _paymentService.ProcessAsync(processPaymentDto, ct);
        return Ok(payment);
    }
}