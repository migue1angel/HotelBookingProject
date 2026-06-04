using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Models;
namespace HotelBooking.Api.Services.Interfaces;

public interface IAuthService
{
    public Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterDto userRegisterDto, CancellationToken ct);
}