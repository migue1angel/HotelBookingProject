using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto.Review;

public sealed class CreateReviewDto
{
    [Required]
    public Guid? GuestId { get; set; }

    [Required]
    public Guid BookingId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(1000, MinimumLength = 10)]
    public string Comment { get; set; } = null!;
}