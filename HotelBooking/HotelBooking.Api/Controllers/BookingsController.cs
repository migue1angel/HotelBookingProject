using HotelBooking.Api.Models.Dto.Booking;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto createBookingDto, CancellationToken ct)
    {
        var booking = await _bookingService.CreateAsync(createBookingDto, ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.BookingId }, booking);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var booking = await _bookingService.GetByIdAsync(id, ct);
        return Ok(booking);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelBookingDto cancelBookingDto, CancellationToken ct)
    {
        await _bookingService.CancelAsync(id, cancelBookingDto, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        await _bookingService.CompleteAsync(id, ct);
        return NoContent();
    }
}