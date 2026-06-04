using HotelBooking.Api.Models.Dto.Review;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public sealed class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewDto createReviewDto, CancellationToken ct)
    {
        var reviewId = await _reviewService.CreateAsync(createReviewDto, ct);
        return Created($"/api/reviews/{reviewId}", new { reviewId });
    }

    [HttpGet("/api/properties/{propertyId:guid}/reviews")]
    public async Task<IActionResult> GetByPropertyId(Guid propertyId, CancellationToken ct)
    {
        var reviews = await _reviewService.GetByPropertyIdAsync(propertyId, ct);
        return Ok(reviews);
    }
}