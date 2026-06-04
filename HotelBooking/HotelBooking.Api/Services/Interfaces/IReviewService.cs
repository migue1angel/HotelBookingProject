using HotelBooking.Api.Models.Dto.Review;

namespace HotelBooking.Api.Services.Interfaces;

public interface IReviewService
{
    Task<Guid> CreateAsync(CreateReviewDto createReviewDto, CancellationToken ct);
    Task<IReadOnlyList<ReviewDto>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct);
}