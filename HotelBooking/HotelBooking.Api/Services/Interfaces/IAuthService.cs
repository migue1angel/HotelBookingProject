using HotelBooking.Api.Models.Dto;

namespace HotelBooking.Api.Services.Interfaces;

public interface IAuthService
{
    public Task<UserRegisterResponse> RegisterAsync(UserRegisterDto userRegisterDto, CancellationToken ct);
}