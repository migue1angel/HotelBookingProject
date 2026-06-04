using System.ComponentModel.DataAnnotations;
using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models.Dto;

public sealed class CreatePropertyDto
{
    [Required]
    public Guid? HostId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(200)]
    public string Name { get; set; } = null!;

    [Required(AllowEmptyStrings = false)]
    [StringLength(2000)]
    public string Description { get; set; } = null!;

    [Required]
    [EnumDataType(typeof(PropertyType))]
    public PropertyType Type { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(250)]
    public string Address { get; set; } = null!;

    [Required]
    [EnumDataType(typeof(PropertyStatus))]
    public PropertyStatus Status { get; set; }

    [Url]
    public string? MainImageUrl { get; set; }
}