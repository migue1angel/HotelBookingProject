using FluentValidation;
using HotelBooking.Api.Models.Dto.Booking;

namespace HotelBooking.Api.Models.Validators;

public sealed class CreateBookingValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.GuestId).NotEmpty();
        RuleFor(x => x.RoomId).NotEmpty();
        RuleFor(x => x.CheckIn)
            .NotEmpty()
            // "_" it as a temporary, throwaway variable
            .GreaterThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today));
        RuleFor(x => x.CheckOut).NotEmpty().GreaterThan(x => x.CheckIn);
        RuleFor(x => x.GuestCount).NotEmpty().GreaterThan(0);
    }
}