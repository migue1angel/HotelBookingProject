namespace HotelBooking.Domain.Primitives;

/// <summary>
/// Represents a domain error with a code and description.
/// Errors are defined statically on each entity/domain class (e.g., UserErrors.NotFound).
/// </summary>
public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string entity, object id) =>
        new($"{entity}.NotFound", $"{entity} with id '{id}' was not found.");

    public static Error Conflict(string entity, string detail) =>
        new($"{entity}.Conflict", detail);

    public static Error Validation(string field, string detail) =>
        new($"Validation.{field}", detail);
}
