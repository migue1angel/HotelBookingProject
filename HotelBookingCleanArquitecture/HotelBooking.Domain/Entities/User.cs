using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Errors;
using HotelBooking.Domain.Events;
using HotelBooking.Domain.Primitives;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities;

/// <summary>
/// Aggregate root: User.
/// Handles identity for both guests and hosts.
/// Note: Password hashing is NOT done here — it's done in the Application layer via IPasswordHasher.
/// </summary>
public sealed class User : AuditableEntity
{
    private User(
        Guid id,
        string firstName,
        string lastName,
        Email email,
        string passwordHash,
        UserRole role) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsEmailVerified = false;
        IsActive = true;
    }

    // Required for EF Core
    private User() { }

    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsActive { get; private set; }
    public string? ProfilePictureUrl { get; private set; }
    public string? PhoneNumber { get; private set; }

    // Navigation properties
    public ICollection<Property> Properties { get; private set; } = [];
    public ICollection<Booking> Bookings { get; private set; } = [];
    public ICollection<Review> Reviews { get; private set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];

    public string FullName => $"{FirstName} {LastName}";

    public static Result<User> Create(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role = UserRole.Guest)
    {
        var emailResult = Email.Create(email);
        if (emailResult.IsFailure)
            return Result.Failure<User>(emailResult.Error);

        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<User>(UserErrors.InvalidFirstName);

        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<User>(UserErrors.InvalidLastName);

        var user = new User(Guid.NewGuid(), firstName.Trim(), lastName.Trim(), emailResult.Value, passwordHash, role);

        user.RaiseDomainEvent(new UserRegisteredDomainEvent(Guid.NewGuid(), DateTime.UtcNow, user.Id, user.Email.Value));

        return user;
    }

    public Result UpdateProfile(string firstName, string lastName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure(UserErrors.InvalidFirstName);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PhoneNumber = phoneNumber;

        return Result.Success();
    }

    public void VerifyEmail() => IsEmailVerified = true;

    public void Deactivate() => IsActive = false;

    public void SetProfilePicture(string url) => ProfilePictureUrl = url;
}
