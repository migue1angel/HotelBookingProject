namespace HotelBooking.Domain.Primitives;

/// <summary>
/// Marker interface for domain events.
/// Domain events are raised inside aggregates and dispatched after persistence.
/// They implement INotification so MediatR can publish them (added in Infrastructure/Application).
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
}
