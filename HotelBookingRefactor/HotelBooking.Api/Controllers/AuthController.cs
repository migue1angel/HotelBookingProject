using HotelBooking.Api.Models.Dto;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService service)
    {
        _authService = service;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDto userRegisterDto, CancellationToken ct)
    {
        var result = await  _authService.RegisterAsync(userRegisterDto, ct);
        return result.IsSuccess 
            ? CreatedAtAction(nameof(Register), new {id = result.Value.Id}, result.Value)
            : BadRequest(new {result.Error.Code, result.Error.Description});
    }
}