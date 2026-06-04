using HotelBooking.Api.Models.Dto.Review;
using HotelBooking.Api.Models.Errors;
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
        var result = await _reviewService.CreateAsync(createReviewDto, ct);
        return result.IsSuccess
            ? Created($"/api/reviews/{result.Value}", new { reviewId = result.Value })
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == BookingErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == BookingErrors.NotAuthorized.Code => Unauthorized(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.BookingNotCompleted.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.AlreadyReviewed.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.InvalidRating.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.CommentTooShort.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code.StartsWith("Validation.", StringComparison.Ordinal) => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }

    [HttpGet("/api/properties/{propertyId:guid}/reviews")]
    public async Task<IActionResult> GetByPropertyId(Guid propertyId, CancellationToken ct)
    {
        var result = await _reviewService.GetByPropertyIdAsync(propertyId, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.Code switch
            {
                var code when code == PropertyErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == BookingErrors.NotFound.Code => NotFound(new { result.Error.Code, result.Error.Description }),
                var code when code == BookingErrors.NotAuthorized.Code => Unauthorized(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.BookingNotCompleted.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.AlreadyReviewed.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.InvalidRating.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code == ReviewErrors.CommentTooShort.Code => BadRequest(new { result.Error.Code, result.Error.Description }),
                var code when code.StartsWith("Validation.", StringComparison.Ordinal) => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
    }
}