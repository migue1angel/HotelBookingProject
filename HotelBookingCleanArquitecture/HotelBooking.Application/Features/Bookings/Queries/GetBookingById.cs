using HotelBooking.Application.Abstractions.Messaging;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Interfaces;
using HotelBooking.Domain.Primitives;

namespace HotelBooking.Application.Features.Bookings.Queries;

public sealed record GetBookingByIdQuery(Guid BookingId, Guid RequestingUserId) : IQuery<BookingDetailResponse>;

public sealed record BookingDetailResponse(
    Guid Id,
    Guid GuestId,
    string GuestName,
    Guid RoomId,
    string RoomName,
    string PropertyName,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int GuestCount,
    int NightCount,
    decimal TotalAmount,
    string Currency,
    string Status,
    DateTime CreatedOnUtc);

public sealed class GetBookingByIdQueryHandler : IQueryHandler<GetBookingByIdQuery, BookingDetailResponse>
{
    private readonly IBookingRepository _bookings;

    public GetBookingByIdQueryHandler(IBookingRepository bookings)
    {
        _bookings = bookings;
    }

    public async Task<Result<BookingDetailResponse>> Handle(GetBookingByIdQuery query, CancellationToken ct)
    {
        var booking = await _bookings.GetByIdWithDetailsAsync(query.BookingId, ct);
        if (booking is null)
            return Result.Failure<BookingDetailResponse>(BookingErrors.NotFound);

        // Authorization: only the guest or the property host can view
        var isGuest = booking.GuestId == query.RequestingUserId;
        var isHost = booking.Room.Property.HostId == query.RequestingUserId;

        if (!isGuest && !isHost)
            return Result.Failure<BookingDetailResponse>(BookingErrors.NotAuthorized);

        return new BookingDetailResponse(
            booking.Id,
            booking.GuestId,
            booking.Guest.FullName,
            booking.RoomId,
            booking.Room.Name,
            booking.Room.Property.Name,
            booking.CheckIn,
            booking.CheckOut,
            booking.GuestCount,
            booking.NightCount,
            booking.TotalAmount.Amount,
            booking.TotalAmount.Currency,
            booking.Status.ToString(),
            booking.CreatedOnUtc);
    }
}
