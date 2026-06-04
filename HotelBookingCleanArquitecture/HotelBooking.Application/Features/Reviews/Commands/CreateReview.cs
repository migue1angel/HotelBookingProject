using FluentValidation;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Reviews.Commands;

public sealed record CreateReviewCommand(
    Guid BookingId,
    Guid GuestId,
    int Rating,
    string Comment) : ICommand<Guid>;

public sealed class CreateReviewValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).NotEmpty().MinimumLength(10).MaximumLength(1000);
    }
}

public sealed class CreateReviewCommandHandler : ICommandHandler<CreateReviewCommand, Guid>
{
    private readonly IBookingRepository _bookings;
    private readonly IReviewRepository _reviews;
    private readonly IPropertyRepository _properties;
    private readonly IUnitOfWork _uow;

    public CreateReviewCommandHandler(
        IBookingRepository bookings,
        IReviewRepository reviews,
        IPropertyRepository properties,
        IUnitOfWork uow)
    {
        _bookings = bookings;
        _reviews = reviews;
        _properties = properties;
        _uow = uow;
    }

    public async Task<Result<Guid>> Handle(CreateReviewCommand cmd, CancellationToken ct)
    {
        var booking = await _bookings.GetByIdWithDetailsAsync(cmd.BookingId, ct);
        if (booking is null)
            return Result.Failure<Guid>(BookingErrors.NotFound);

        if (booking.GuestId != cmd.GuestId)
            return Result.Failure<Guid>(BookingErrors.NotAuthorized);

        if (booking.Status != BookingStatus.Completed)
            return Result.Failure<Guid>(ReviewErrors.BookingNotCompleted);

        if (await _reviews.ExistsForBookingAsync(cmd.BookingId, ct))
            return Result.Failure<Guid>(ReviewErrors.AlreadyReviewed);

        var propertyId = booking.Room.Property.Id;

        var reviewResult = Review.Create(booking.Id, propertyId, cmd.GuestId, cmd.Rating, cmd.Comment);
        if (reviewResult.IsFailure)
            return Result.Failure<Guid>(reviewResult.Error);

        _reviews.Add(reviewResult.Value);

        // Update property rating
        var property = await _properties.GetByIdAsync(propertyId, ct);
        property?.UpdateRating(cmd.Rating);
        if (property is not null)
            _properties.Update(property);

        await _uow.SaveChangesAsync(ct);

        return reviewResult.Value.Id;
    }
}
