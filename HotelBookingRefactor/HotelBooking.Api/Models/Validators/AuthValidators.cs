using FluentValidation;
using HotelBooking.Api.Models.Dto;

namespace HotelBooking.Api.Models.Validators;

public sealed class AuthValidators : AbstractValidator<UserRegisterDto>
{
    public AuthValidators()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(250);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
    }

}
