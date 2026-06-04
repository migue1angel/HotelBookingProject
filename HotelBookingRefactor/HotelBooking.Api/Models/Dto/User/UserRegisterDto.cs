using System.ComponentModel.DataAnnotations;
using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models.Dto;

public class UserRegisterDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public UserRole Role { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public string? PhoneNumber { get; set; }
}