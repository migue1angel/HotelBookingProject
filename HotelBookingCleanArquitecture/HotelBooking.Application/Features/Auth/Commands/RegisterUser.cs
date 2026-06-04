using FluentValidation;
using HotelBooking.Application.Abstractions.Authentication;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Auth.Commands;

// ─── Command ───
public sealed record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    UserRole Role = UserRole.Guest) : ICommand<RegisterUserResponse>;

public sealed record RegisterUserResponse(Guid UserId, string Email, string FullName);

// ─── Validator ───
public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
    }
}

// ─── Handler ───
public sealed class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, RegisterUserResponse>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public RegisterUserCommandHandler(IUserRepository users, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _users = users;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<Result<RegisterUserResponse>> Handle(RegisterUserCommand cmd, CancellationToken ct)
    {
        if (await _users.ExistsByEmailAsync(cmd.Email, ct))
            return Result.Failure<RegisterUserResponse>(UserErrors.EmailAlreadyInUse);

        var passwordHash = _hasher.Hash(cmd.Password);

        var userResult = User.Create(cmd.FirstName, cmd.LastName, cmd.Email, passwordHash, cmd.Role);
        if (userResult.IsFailure)
            return Result.Failure<RegisterUserResponse>(userResult.Error);

        _users.Add(userResult.Value);
        await _uow.SaveChangesAsync(ct);

        return new RegisterUserResponse(userResult.Value.Id, userResult.Value.Email.Value, userResult.Value.FullName);
    }
}
