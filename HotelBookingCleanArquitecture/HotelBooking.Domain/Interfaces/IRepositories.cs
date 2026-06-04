using HotelBooking.Domain.Entities;

namespace HotelBooking.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    void Add(User user);
    void Update(User user);
}

public interface IPropertyRepository
{
    Task<Property?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Property?> GetByIdWithRoomsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Property>> SearchAsync(PropertySearchFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Property>> GetByHostIdAsync(Guid hostId, CancellationToken ct = default);
    void Add(Property property);
    void Update(Property property);
}

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Room?> GetByIdWithBookingsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Room>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct = default);
    void Add(Room room);
    void Update(Room room);
}

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Booking?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetByGuestIdAsync(Guid guestId, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default);
    void Add(Booking booking);
    void Update(Booking booking);
}

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Review?> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default);
    Task<IReadOnlyList<Review>> GetByPropertyIdAsync(Guid propertyId, CancellationToken ct = default);
    Task<bool> ExistsForBookingAsync(Guid bookingId, CancellationToken ct = default);
    void Add(Review review);
}

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Payment?> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default);
    void Add(Payment payment);
    void Update(Payment payment);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);
    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct = default);
    void Add(RefreshToken token);
    void Update(RefreshToken token);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Filter object for property search queries.</summary>
public sealed class PropertySearchFilter
{
    public string? City { get; init; }
    public string? Country { get; init; }
    public DateOnly? CheckIn { get; init; }
    public DateOnly? CheckOut { get; init; }
    public int? Guests { get; init; }
    public decimal? MaxPricePerNight { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
