using HotelBooking.Api.Models.Enums;

namespace HotelBooking.Api.Models;

public class User
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsActive { get; private set; }
    public string? ProfilePictureUrl { get; private set; }
    public string? PhoneNumber { get; private set; }

    public ICollection<Property> Properties { get; private set; } = [];
    public ICollection<Booking> Bookings { get; private set; } = [];
    public ICollection<Review> Reviews { get; private set; } = [];

    public string FullName => $"{FirstName} {LastName}";


    public User(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role,
        string? profilePictureUrl = null,
        string? phoneNumber = null
    )
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsEmailVerified = false;
        IsActive = true;
        ProfilePictureUrl = profilePictureUrl;
        PhoneNumber = phoneNumber;
    }
// To get rid of the warnings caused by EF Core's mandatory empty constructor,
// there are two options:
//
// Option A Assign = default!; or = null!; directly
// in the property declarations. This tells the compiler: "Ignore the warnings in any
// constructor, I guarantee this won't be null in the end."
//
// Option B: Use #pragma disable/restore directives
// surrounding only the empty constructor, so the compiler 'closes its eyes' just for
// that section of code.
//#pragma warning disable CS8618 

    private User(){ }
    
}