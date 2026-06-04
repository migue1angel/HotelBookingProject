using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto.Payment;

public sealed class ProcessPaymentDto
{
    [Required]
    public Guid? GuestId { get; set; }

    [Required]
    public Guid BookingId { get; set; }

    public string? PaymentMethodToken { get; set; }
}