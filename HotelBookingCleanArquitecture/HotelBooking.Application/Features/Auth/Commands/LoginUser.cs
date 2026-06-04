using FluentValidation;
using HotelBooking.Application.Abstractions.Authentication;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Auth.Commands;

// ─── Command ───
public sealed record LoginUserCommand(string Email, string Password) : ICommand<LoginUserResponse>;

public sealed record LoginUserResponse(
    string AccessToken,
    string RefreshToken,
    string Email,
    string FullName,
    string Role);

// ─── Validator ───
public sealed class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

// ─── Handler ───
public sealed class LoginUserCommandHandler : ICommandHandler<LoginUserCommand, LoginUserResponse>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;

    public LoginUserCommandHandler(
        IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork uow)
    {
        _users = users;
        _hasher = hasher;
        _tokenService = tokenService;
        _refreshTokens = refreshTokens;
        _uow = uow;
    }

    public async Task<Result<LoginUserResponse>> Handle(LoginUserCommand cmd, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(cmd.Email.ToLowerInvariant(), ct);

        if (user is null || !_hasher.Verify(cmd.Password, user.PasswordHash))
            return Result.Failure<LoginUserResponse>(UserErrors.InvalidCredentials);

        if (!user.IsActive)
            return Result.Failure<LoginUserResponse>(UserErrors.AccountInactive);

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email.Value, user.Role.ToString());
        var rawRefreshToken = _tokenService.GenerateRefreshToken();

        var refreshToken = RefreshToken.Create(user.Id, rawRefreshToken);
        _refreshTokens.Add(refreshToken);
        await _uow.SaveChangesAsync(ct);

        return new LoginUserResponse(accessToken, rawRefreshToken, user.Email.Value, user.FullName, user.Role.ToString());
    }
}
