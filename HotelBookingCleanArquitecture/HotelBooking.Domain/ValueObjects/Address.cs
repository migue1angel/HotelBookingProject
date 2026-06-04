using HotelBooking.Domain.Primitives;

namespace HotelBooking.Domain.ValueObjects;

/// <summary>
/// Value Object: Address. Stored as owned entity in EF Core (no separate table).
/// </summary>
public sealed class Address : IEquatable<Address>
{
    private Address(string street, string city, string state, string country, string zipCode)
    {
        Street = street;
        City = city;
        State = state;
        Country = country;
        ZipCode = zipCode;
    }

    private Address() { }

    public string Street { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public string State { get; private set; } = default!;
    public string Country { get; private set; } = default!;
    public string ZipCode { get; private set; } = default!;

    public static Result<Address> Create(string street, string city, string state, string country, string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street))
            return Result.Failure<Address>(new Error("Address.InvalidStreet", "Street is required."));
        if (string.IsNullOrWhiteSpace(city))
            return Result.Failure<Address>(new Error("Address.InvalidCity", "City is required."));
        if (string.IsNullOrWhiteSpace(country) || country.Length != 2)
            return Result.Failure<Address>(new Error("Address.InvalidCountry", "Country must be a 2-letter ISO code (e.g. US, AR)."));
        if (string.IsNullOrWhiteSpace(zipCode))
            return Result.Failure<Address>(new Error("Address.InvalidZipCode", "Zip code is required."));

        return new Address(street.Trim(), city.Trim(), state.Trim(), country.ToUpperInvariant(), zipCode.Trim());
    }

    public bool Equals(Address? other) =>
        other is not null &&
        Street == other.Street &&
        City == other.City &&
        Country == other.Country &&
        ZipCode == other.ZipCode;

    public override bool Equals(object? obj) => obj is Address address && Equals(address);
    public override int GetHashCode() => HashCode.Combine(Street, City, Country, ZipCode);
    public override string ToString() => $"{Street}, {City}, {State}, {Country} {ZipCode}";
}
