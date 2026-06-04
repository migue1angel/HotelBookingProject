using FluentValidation;
using HotelBooking.Application.Abstractions.Authentication;
using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Auth.Commands;

// ─── Command ───
public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<RefreshTokenResponse>;
public sealed record RefreshTokenResponse(string AccessToken, string RefreshToken);

// ─── Validator ───
public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator() =>
        RuleFor(x => x.RefreshToken).NotEmpty();
}

// ─── Handler ───
public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _uow;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IUserRepository users,
        ITokenService tokenService,
        IUnitOfWork uow)
    {
        _refreshTokens = refreshTokens;
        _users = users;
        _tokenService = tokenService;
        _uow = uow;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand cmd, CancellationToken ct)
    {
        var token = await _refreshTokens.GetByTokenAsync(cmd.RefreshToken, ct);

        if (token is null || !token.IsActive)
            return Result.Failure<RefreshTokenResponse>(UserErrors.InvalidRefreshToken);

        var user = await _users.GetByIdAsync(token.UserId, ct);
        if (user is null || !user.IsActive)
            return Result.Failure<RefreshTokenResponse>(UserErrors.InvalidRefreshToken);

        token.Revoke();
        _refreshTokens.Update(token);

        var newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email.Value, user.Role.ToString());
        var rawNewRefreshToken = _tokenService.GenerateRefreshToken();

        var newRefreshToken = RefreshToken.Create(user.Id, rawNewRefreshToken);
        _refreshTokens.Add(newRefreshToken);

        await _uow.SaveChangesAsync(ct);

        return new RefreshTokenResponse(newAccessToken, rawNewRefreshToken);
    }
}
