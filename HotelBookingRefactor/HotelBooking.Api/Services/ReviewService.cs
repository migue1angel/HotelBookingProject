using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Review;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class ReviewService(AppDbContext dbContext) : IReviewService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<Result<Guid>> CreateAsync(CreateReviewDto createReviewDto, CancellationToken ct)
    {
        if (createReviewDto.GuestId == null || createReviewDto.GuestId == Guid.Empty)
        {
            return Result.Failure<Guid>(Error.Validation(nameof(createReviewDto.GuestId), "Guest ID is required and must be a valid GUID."));
        }

        var booking = await _dbContext.Bookings
            .Include(b => b.Room)
            .ThenInclude(r => r.Property)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == createReviewDto.BookingId, ct);

        if (booking is null)
        {
            return Result.Failure<Guid>(BookingErrors.NotFound);
        }

        if (booking.GuestId != createReviewDto.GuestId.Value)
        {
            return Result.Failure<Guid>(BookingErrors.NotAuthorized);
        }

        if (booking.Status != BookingStatus.Completed)
        {
            return Result.Failure<Guid>(ReviewErrors.BookingNotCompleted);
        }

        if (booking.Review is not null)
        {
            return Result.Failure<Guid>(ReviewErrors.AlreadyReviewed);
        }

        if (createReviewDto.Rating < 1 || createReviewDto.Rating > 5)
        {
            return Result.Failure<Guid>(ReviewErrors.InvalidRating);
        }

        if (string.IsNullOrWhiteSpace(createReviewDto.Comment) || createReviewDto.Comment.Trim().Length < 10)
        {
            return Result.Failure<Guid>(ReviewErrors.CommentTooShort);
        }

        var property = await _dbContext.Properties.FirstOrDefaultAsync(p => p.Id == booking.Room.PropertyId, ct);
        if (property is null)
        {
            return Result.Failure<Guid>(PropertyErrors.NotFound);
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

        return Result.Success(review.Id);
    }

    public async Task<Result<IReadOnlyList<ReviewDto>>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct)
    {
        var propertyExists = await _dbContext.Properties.AnyAsync(property => property.Id == propertyId, ct);
        if (!propertyExists)
        {
            return Result.Failure<IReadOnlyList<ReviewDto>>(PropertyErrors.NotFound);
        }

        var reviews = await _dbContext.Reviews
            .Where(review => review.PropertyId == propertyId)
            .OrderByDescending(review => review.Id)
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<ReviewDto>>(reviews
            .Select(review => new ReviewDto(
                review.Id,
                review.BookingId,
                review.PropertyId,
                review.GuestId,
                review.Rating,
                review.Comment,
                review.HostResponse,
                review.HostResponseOnUtc))
            .ToList());
    }
}