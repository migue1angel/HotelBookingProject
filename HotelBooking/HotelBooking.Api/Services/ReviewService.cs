using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Review;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class ReviewService(AppDbContext dbContext) : IReviewService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Guid> CreateAsync(CreateReviewDto createReviewDto, CancellationToken ct)
    {
        if (createReviewDto.GuestId == null || createReviewDto.GuestId == Guid.Empty)
        {
            throw new InvalidOperationException("Guest ID is required and must be a valid GUID.");
        }

        var booking = await _dbContext.Bookings
            .Include(b => b.Room)
            .ThenInclude(r => r.Property)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == createReviewDto.BookingId, ct);

        if (booking is null)
        {
            throw new KeyNotFoundException("Booking was not found.");
        }

        if (booking.GuestId != createReviewDto.GuestId.Value)
        {
            throw new UnauthorizedAccessException("You are not authorized to perform this action.");
        }

        if (booking.Status != BookingStatus.Completed)
        {
            throw new InvalidOperationException("You can only review a completed booking.");
        }

        if (booking.Review is not null)
        {
            throw new InvalidOperationException("This booking has already been reviewed.");
        }

        if (createReviewDto.Rating < 1 || createReviewDto.Rating > 5)
        {
            throw new InvalidOperationException("Rating must be between 1 and 5.");
        }

        if (string.IsNullOrWhiteSpace(createReviewDto.Comment) || createReviewDto.Comment.Trim().Length < 10)
        {
            throw new InvalidOperationException("Comment must be at least 10 characters.");
        }

        var property = await _dbContext.Properties.FirstOrDefaultAsync(p => p.Id == booking.Room.PropertyId, ct);
        if (property is null)
        {
            throw new KeyNotFoundException("Property was not found.");
        }

        var review = new Review(
            property.Id,
            booking.Id,
            createReviewDto.GuestId.Value,
            createReviewDto.Rating,
            createReviewDto.Comment.Trim());

        _dbContext.Reviews.Add(review);
        property.UpdateRating(createReviewDto.Rating);
        await _dbContext.SaveChangesAsync(ct);

        return review.Id;
    }

    public async Task<IReadOnlyList<ReviewDto>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct)
    {
        var reviews = await _dbContext.Reviews
            .Where(review => review.PropertyId == propertyId)
            .OrderByDescending(review => review.Id)
            .ToListAsync(ct);

        return reviews
            .Select(review => new ReviewDto(
                review.Id,
                review.BookingId,
                review.PropertyId,
                review.GuestId,
                review.Rating,
                review.Comment,
                review.HostResponse,
                review.HostResponseOnUtc))
            .ToList();
    }
}