using HotelBooking.Domain.Primitives;

namespace HotelBooking.Domain.Entities;

public sealed class RefreshToken : Entity
{
    private RefreshToken(Guid id, Guid userId, string token, DateTime expiresOnUtc) : base(id)
    {
        UserId = userId;
        Token = token;
        ExpiresOnUtc = expiresOnUtc;
    }

    private RefreshToken() { }

    public Guid UserId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTime ExpiresOnUtc { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedOnUtc { get; private set; }

    // Navigation
    public User User { get; private set; } = default!;

    public bool IsExpired => DateTime.UtcNow >= ExpiresOnUtc;
    public bool IsActive => !IsRevoked && !IsExpired;

    public static RefreshToken Create(Guid userId, string token, int expirationDays = 7) =>
        new(Guid.NewGuid(), userId, token, DateTime.UtcNow.AddDays(expirationDays));

    public void Revoke()
    {
        IsRevoked = true;
        RevokedOnUtc = DateTime.UtcNow;
    }
}
