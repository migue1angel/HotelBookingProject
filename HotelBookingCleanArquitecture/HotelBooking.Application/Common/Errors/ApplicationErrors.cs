using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Common.Errors;

public static class ApplicationErrors
{
    public static readonly Error Unauthorized = new("App.Unauthorized", "You must be authenticated.");
    public static readonly Error Forbidden = new("App.Forbidden", "You do not have permission.");
}
