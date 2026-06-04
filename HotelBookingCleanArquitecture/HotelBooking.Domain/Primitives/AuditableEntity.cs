namespace HotelBooking.Domain.Primitives;

/// <summary>
/// Extends Entity with audit fields. Use for entities that require tracking of creation/modification.
/// </summary>
public abstract class AuditableEntity : Entity
{
    protected AuditableEntity(Guid id) : base(id) { }
    protected AuditableEntity() { }

    public DateTime CreatedOnUtc { get; set; }
    public DateTime? ModifiedOnUtc { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public Guid? ModifiedByUserId { get; set; }
}
