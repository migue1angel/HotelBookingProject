using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto.Booking;

public sealed class CreateBookingDto
{
    [Required]
    public Guid? GuestId { get; set; }

    [Required]
    public Guid RoomId { get; set; }

    [Required]
    public DateOnly CheckIn { get; set; }

    [Required]
    public DateOnly CheckOut { get; set; }

    [Range(1, 20)]
    public int GuestCount { get; set; }
}