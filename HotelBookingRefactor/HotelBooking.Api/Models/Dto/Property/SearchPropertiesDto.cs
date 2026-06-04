using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto;

public sealed class SearchPropertiesDto
{
    [StringLength(100)]
    public string? Address { get; set; }

    [Range(1, 100)]
    public int Guests { get; set; }

    [Range(0.01, 10000)]
    public decimal? MaxPricePerNight { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
