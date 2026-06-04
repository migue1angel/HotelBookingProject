using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Review;

namespace HotelBooking.Api.Services.Interfaces;

public interface IReviewService
{
    Task<Result<Guid>> CreateAsync(CreateReviewDto createReviewDto, CancellationToken ct);
    Task<Result<IReadOnlyList<ReviewDto>>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct);
}