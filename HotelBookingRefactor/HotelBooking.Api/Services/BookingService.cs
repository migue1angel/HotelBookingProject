using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Booking;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Models.Errors;
using HotelBooking.Api.Models.Validators;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace HotelBooking.Api.Services;

public sealed class BookingService : IBookingService
{
    private readonly AppDbContext _dbContext;
    private readonly CreateBookingValidator _createBookingValidator;

    public BookingService(AppDbContext dbContext, CreateBookingValidator createBookingValidator)
    {
        _dbContext = dbContext;
        _createBookingValidator = createBookingValidator;
    }

    public async Task<Result<BookingCreatedDto>> CreateAsync(CreateBookingDto createBookingDto, CancellationToken ct)
    {
        var validation = await _createBookingValidator.ValidateAsync(createBookingDto, ct);
        if (!validation.IsValid)
        {
            var allFailures = string.Join(";", validation.Errors.Select(f => $"{f.PropertyName}:  {f.ErrorMessage}"));
            return Result.Failure<BookingCreatedDto>(Error.Validation("Validation Failure", allFailures));
        }

        var guestExists = await _dbContext.Users.AnyAsync(user => user.Id == createBookingDto.GuestId, ct);
        if (!guestExists)
        {
            return Result.Failure<BookingCreatedDto>(UserErrors.NotFound);
        }

        var room = await _dbContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == createBookingDto.RoomId, ct);

        if (room is null)
        {
            return Result.Failure<BookingCreatedDto>(RoomErrors.NotFound);
        }

        if (room.Status != RoomStatus.Available)
        {
            return Result.Failure<BookingCreatedDto>(BookingErrors.RoomNotAvailable);
        }

        if (createBookingDto.GuestCount > room.MaxGuests)
        {
            return Result.Failure<BookingCreatedDto>(BookingErrors.GuestCountExceedsCapacity);
        }

        var hasOverlappingBooking = await _dbContext.Bookings.AnyAsync(booking =>
            booking.RoomId == createBookingDto.RoomId &&
            booking.Status != BookingStatus.Cancelled &&
            booking.Status != BookingStatus.Rejected &&
            booking.CheckIn < createBookingDto.CheckOut &&
            booking.CheckOut > createBookingDto.CheckIn, ct);

        if (hasOverlappingBooking)
        {
            return Result.Failure<BookingCreatedDto>(BookingErrors.RoomNotAvailable);
        }

        var nights = createBookingDto.CheckOut.DayNumber - createBookingDto.CheckIn.DayNumber;
        var totalAmount = room.PricePerNight * nights;

        var booking = new Booking(
            createBookingDto.GuestId,
            createBookingDto.RoomId,
            createBookingDto.CheckIn,
            createBookingDto.CheckOut,
            createBookingDto.GuestCount,
            totalAmount);

        _dbContext.Bookings.Add(booking);
        await _dbContext.SaveChangesAsync(ct);

        return new BookingCreatedDto(booking.Id, booking.TotalAmount, "USD");
    }

    public async Task<Result<BookingDetailDto>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

        if (booking is null)
        {
            return Result.Failure<BookingDetailDto>(BookingErrors.NotFound);
        }

        return new BookingDetailDto(
            booking.Id,
            booking.GuestId,
            booking.RoomId,
            booking.CheckIn,
            booking.CheckOut,
            booking.GuestCount,
            booking.TotalAmount,
            booking.Status.ToString(),
            booking.CancellationReason);
    }

    public async Task<Result> CancelAsync(Guid id, CancelBookingDto cancelBookingDto, CancellationToken ct)
    {
        if (cancelBookingDto.GuestId == null || cancelBookingDto.GuestId == Guid.Empty)
        {
            return Result.Failure(Error.Validation("Validation Failure", "GuestId is required for cancellation.")); // Or throw an exception
        }

        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (booking is null)
        {
            return Result.Failure(BookingErrors.NotFound);
        }

        if (booking.GuestId != cancelBookingDto.GuestId.Value)
        {
            return Result.Failure(BookingErrors.NotAuthorized);
        }

        if (booking.Status is BookingStatus.Completed or BookingStatus.Cancelled or BookingStatus.Rejected)
        {
            return Result.Failure(BookingErrors.CannotCancelInCurrentStatus);
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancellationReason = cancelBookingDto.Reason.Trim();
        booking.CancelledOnUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CompleteAsync(Guid id, CancellationToken ct)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (booking is null)
        {
            return Result.Failure(BookingErrors.NotFound);
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            return Result.Failure(BookingErrors.CannotCompleteNonConfirmed);
        }

        booking.Status = BookingStatus.Completed;
        booking.CompletedOnUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return Result.Success();
    }
}