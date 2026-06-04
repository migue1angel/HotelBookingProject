using System.ComponentModel.DataAnnotations;
using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models.Dto;

public class UserRegisterDto
{
    [Required(AllowEmptyStrings = false)] public string FirstName { get; set; } = null!;

    [Required(AllowEmptyStrings = false)] public string LastName { get; set; } = null!;

    [Required] [EmailAddress] public string Email { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = null!;

    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }

    [Url] public string? ProfilePictureUrl { get; set; }

    [Phone] public string? PhoneNumber { get; set; }
}