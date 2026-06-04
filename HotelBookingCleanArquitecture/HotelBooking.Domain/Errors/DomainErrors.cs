using HotelBooking.Domain.Primitives;

namespace HotelBooking.Domain.Errors;

public static class UserErrors
{
    public static readonly Error NotFound = new("User.NotFound", "The user with the specified ID was not found.");
    public static readonly Error EmailAlreadyInUse = new("User.EmailAlreadyInUse", "This email address is already registered.");
    public static readonly Error InvalidCredentials = new("User.InvalidCredentials", "Email or password is incorrect.");
    public static readonly Error InvalidFirstName = new("User.InvalidFirstName", "First name is required.");
    public static readonly Error InvalidLastName = new("User.InvalidLastName", "Last name is required.");
    public static readonly Error AccountInactive = new("User.AccountInactive", "This account has been deactivated.");
    public static readonly Error NotAuthorized = new("User.NotAuthorized", "You are not authorized to perform this action.");
    public static readonly Error InvalidRefreshToken = new("User.InvalidRefreshToken", "The refresh token is invalid or expired.");
}

public static class PropertyErrors
{
    public static readonly Error NotFound = new("Property.NotFound", "The property with the specified ID was not found.");
    public static readonly Error InvalidName = new("Property.InvalidName", "Property name is required.");
    public static readonly Error InvalidDescription = new("Property.InvalidDescription", "Property description is required.");
    public static readonly Error DescriptionTooShort = new("Property.DescriptionTooShort", "Description must be at least 50 characters.");
    public static readonly Error NoRoomsToActivate = new("Property.NoRooms", "A property must have at least one room before activation.");
    public static readonly Error NotOwnedByUser = new("Property.NotOwned", "You do not own this property.");
}

public static class RoomErrors
{
    public static readonly Error NotFound = new("Room.NotFound", "The room with the specified ID was not found.");
    public static readonly Error InvalidName = new("Room.InvalidName", "Room name is required.");
    public static readonly Error InvalidMaxGuests = new("Room.InvalidMaxGuests", "Max guests must be between 1 and 20.");
    public static readonly Error NotBelongsToProperty = new("Room.NotBelongsToProperty", "This room does not belong to the specified property.");
}

public static class BookingErrors
{
    public static readonly Error NotFound = new("Booking.NotFound", "The booking with the specified ID was not found.");
    public static readonly Error InvalidDateRange = new("Booking.InvalidDateRange", "Check-out date must be after check-in date.");
    public static readonly Error CheckInInPast = new("Booking.CheckInInPast", "Check-in date cannot be in the past.");
    public static readonly Error InvalidGuestCount = new("Booking.InvalidGuestCount", "Guest count must be at least 1.");
    public static readonly Error GuestCountExceedsCapacity = new("Booking.GuestCountExceedsCapacity", "Guest count exceeds room capacity.");
    public static readonly Error RoomNotAvailable = new("Booking.RoomNotAvailable", "The room is not available for the selected dates.");
    public static readonly Error CannotConfirmNonPending = new("Booking.CannotConfirm", "Only pending bookings can be confirmed.");
    public static readonly Error CannotCancelInCurrentStatus = new("Booking.CannotCancel", "Booking cannot be cancelled in its current status.");
    public static readonly Error CannotCompleteNonConfirmed = new("Booking.CannotComplete", "Only confirmed bookings can be completed.");
    public static readonly Error CannotRejectNonPending = new("Booking.CannotReject", "Only pending bookings can be rejected.");
    public static readonly Error NotAuthorized = new("Booking.NotAuthorized", "You are not authorized to modify this booking.");
}

public static class ReviewErrors
{
    public static readonly Error NotFound = new("Review.NotFound", "The review with the specified ID was not found.");
    public static readonly Error InvalidRating = new("Review.InvalidRating", "Rating must be between 1 and 5.");
    public static readonly Error CommentTooShort = new("Review.CommentTooShort", "Comment must be at least 10 characters.");
    public static readonly Error BookingNotCompleted = new("Review.BookingNotCompleted", "You can only review a completed booking.");
    public static readonly Error AlreadyReviewed = new("Review.AlreadyReviewed", "This booking has already been reviewed.");
    public static readonly Error InvalidHostResponse = new("Review.InvalidHostResponse", "Host response cannot be empty.");
    public static readonly Error HostResponseAlreadyExists = new("Review.HostResponseAlreadyExists", "A response has already been submitted.");
    public static readonly Error NotPropertyOwner = new("Review.NotPropertyOwner", "Only the property owner can respond to reviews.");
}

public static class PaymentErrors
{
    public static readonly Error NotFound = new("Payment.NotFound", "Payment not found.");
    public static readonly Error CannotProcessNonPending = new("Payment.CannotProcess", "Only pending payments can be processed.");
    public static readonly Error CannotRefundNonSucceeded = new("Payment.CannotRefund", "Only succeeded payments can be refunded.");
    public static readonly Error ProcessingFailed = new("Payment.ProcessingFailed", "Payment processing failed. Please try again.");
}
