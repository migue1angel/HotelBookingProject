using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    public AuthService(AppDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserRegisterResponse> RegisterAsync(UserRegisterDto userRegisterDto, CancellationToken ct)
    {
        var userExists = await _dbContext.Users.AnyAsync(u => u.Email == userRegisterDto.Email, ct);
        if (userExists)
        {
            throw new InvalidOperationException("Email already exists");
        }
        
        var hashedPassword = _passwordHasher.Hash(userRegisterDto.Password);
        
        var user = new User(
            userRegisterDto.FirstName,
            userRegisterDto.LastName,
            userRegisterDto.Email,
            hashedPassword,
            userRegisterDto.Role,
            userRegisterDto.ProfilePictureUrl,
            userRegisterDto.PhoneNumber
        );
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(ct);
        return new UserRegisterResponse(user.Id, user.FirstName, user.LastName, user.Email);
    }
}