using System.Text.Json;
using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Models.Validators;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public class AuthService(AppDbContext dbContext, IPasswordHasher passwordHasher, AuthValidators authValidators)
    : IAuthService
{
    public async Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterDto userRegisterDto, CancellationToken ct)
    {
        var validation = await authValidators.ValidateAsync(userRegisterDto, ct);
        if (!validation.IsValid)
        {
            var allFailures = string.Join("; ", validation.Errors.Select(f => $"{f.PropertyName}: {f.ErrorMessage}"));
            return Result.Failure<UserRegisterResponse>(Error.Validation("ValidationError", allFailures));
        }
        var userExists = await dbContext.Users.AnyAsync(u => u.Email == userRegisterDto.Email, ct);
        if (userExists)
        {
            return Result.Failure<UserRegisterResponse>(UserErrors.EmailAlreadyInUse);
        }

        var hashedPassword = passwordHasher.Hash(userRegisterDto.Password);

        var user = new User(
            userRegisterDto.FirstName,
            userRegisterDto.LastName,
            userRegisterDto.Email,
            hashedPassword,
            userRegisterDto.Role,
            userRegisterDto.ProfilePictureUrl,
            userRegisterDto.PhoneNumber
        );
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(ct);
        return new UserRegisterResponse(user.Id, user.FirstName, user.LastName, user.Email);
    }
}