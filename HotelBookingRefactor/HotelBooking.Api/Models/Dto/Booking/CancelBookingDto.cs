using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto.Booking;

public sealed class CancelBookingDto
{
    [Required]
    public Guid? GuestId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(250)]
    public string Reason { get; set; } = null!;
}