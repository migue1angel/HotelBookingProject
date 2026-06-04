using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.Models.Dto.Room;

public sealed class CreateRoomDto
{
    [Required]
    public Guid? HostId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(200)]
    public string Name { get; set; } = null!;

    [Required(AllowEmptyStrings = false)]
    [StringLength(1000)]
    public string Description { get; set; } = null!;

    [Range(1, 20)]
    public int MaxGuests { get; set; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal PricePerNight { get; set; }
}