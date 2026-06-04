namespace HotelBooking.Api.Models.Enums;

public enum UserRole
{
    Guest = 1,
    Host = 2,
    Admin = 3
}

public enum BookingStatus
{
    Pending = 1,        // Created, awaiting payment
    Confirmed = 2,      // Payment received
    Cancelled = 3,      // Cancelled by guest or host
    Completed = 4,      // Stay completed
    Rejected = 5        // Rejected by host
}

public enum PropertyStatus
{
    Draft = 1,
    Active = 2,
    Inactive = 3,
    Suspended = 4
}

public enum RoomStatus
{
    Available = 1,
    Maintenance = 2,
    Inactive = 3
}

public enum PaymentStatus
{
    Pending = 1,
    Succeeded = 2,
    Failed = 3,
    Refunded = 4
}

public enum PropertyType
{
    Hotel = 1,
    Apartment = 2,
    House = 3,
    Villa = 4,
    Hostel = 5
}
