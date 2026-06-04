using HotelBooking.Api.Data;
using HotelBooking.Api.Models;
using HotelBooking.Api.Models.Dto.Booking;
using HotelBooking.Api.Models.Enums;
using HotelBooking.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Services;

public sealed class BookingService(AppDbContext dbContext) : IBookingService
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<BookingCreatedDto> CreateAsync(CreateBookingDto createBookingDto, CancellationToken ct)
    {
        if (createBookingDto.GuestId == null || createBookingDto.GuestId == Guid.Empty)
        {
            throw new InvalidOperationException("Guest ID is required and must be a valid GUID.");
        }

        if (createBookingDto.CheckIn >= createBookingDto.CheckOut)
        {
            throw new InvalidOperationException("Check-out date must be after check-in date.");
        }

        if (createBookingDto.CheckIn < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new InvalidOperationException("Check-in date cannot be in the past.");
        }

        if (createBookingDto.GuestCount < 1)
        {
            throw new InvalidOperationException("Guest count must be at least 1.");
        }

        var guestExists = await _dbContext.Users.AnyAsync(user => user.Id == createBookingDto.GuestId.Value, ct);
        if (!guestExists)
        {
            throw new KeyNotFoundException("Guest was not found.");
        }

        var room = await _dbContext.Rooms
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == createBookingDto.RoomId, ct);

        if (room is null)
        {
            throw new KeyNotFoundException("Room was not found.");
        }

        if (room.Status != RoomStatus.Available)
        {
            throw new InvalidOperationException("The room is not available for the selected dates.");
        }

        if (createBookingDto.GuestCount > room.MaxGuests)
        {
            throw new InvalidOperationException("Guest count exceeds room capacity.");
        }

        var hasOverlappingBooking = await _dbContext.Bookings.AnyAsync(booking =>
            booking.RoomId == createBookingDto.RoomId &&
            booking.Status != BookingStatus.Cancelled &&
            booking.Status != BookingStatus.Rejected &&
            booking.CheckIn < createBookingDto.CheckOut &&
            booking.CheckOut > createBookingDto.CheckIn, ct);

        if (hasOverlappingBooking)
        {
            throw new InvalidOperationException("The room is not available for the selected dates.");
        }

        var nights = createBookingDto.CheckOut.DayNumber - createBookingDto.CheckIn.DayNumber;
        var totalAmount = room.PricePerNight * nights;

        var booking = new Booking(
            createBookingDto.GuestId.Value,
            createBookingDto.RoomId,
            createBookingDto.CheckIn,
            createBookingDto.CheckOut,
            createBookingDto.GuestCount,
            totalAmount);

        _dbContext.Bookings.Add(booking);
        await _dbContext.SaveChangesAsync(ct);

        return new BookingCreatedDto(booking.Id, booking.TotalAmount, "USD");
    }

    public async Task<BookingDetailDto> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

        if (booking is null)
        {
            throw new KeyNotFoundException($"The booking with ID '{id}' does not exist.");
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

    public async Task CancelAsync(Guid id, CancelBookingDto cancelBookingDto, CancellationToken ct)
    {
        if (cancelBookingDto.GuestId == null || cancelBookingDto.GuestId == Guid.Empty)
        {
            throw new InvalidOperationException("Guest ID is required and must be a valid GUID.");
        }

        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (booking is null)
        {
            throw new KeyNotFoundException($"The booking with ID '{id}' does not exist.");
        }

        if (booking.GuestId != cancelBookingDto.GuestId.Value)
        {
            throw new UnauthorizedAccessException("You are not authorized to modify this booking.");
        }

        if (booking.Status is BookingStatus.Completed or BookingStatus.Cancelled or BookingStatus.Rejected)
        {
            throw new InvalidOperationException("Booking cannot be cancelled in its current status.");
        }

        booking.Cancel(cancelBookingDto.Reason.Trim());
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task CompleteAsync(Guid id, CancellationToken ct)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (booking is null)
        {
            throw new KeyNotFoundException($"The booking with ID '{id}' does not exist.");
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException("Only confirmed bookings can be completed.");
        }

        booking.Complete();
        await _dbContext.SaveChangesAsync(ct);
    }
}