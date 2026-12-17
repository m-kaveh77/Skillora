
namespace Skillora.Domain.Common;

public abstract class AuditableEntity : AggregateRoot
{
    public DateTimeOffset CreatedAtUtc { get; protected set; }

    public Guid? CreatedByUserId { get; protected set; }

    public DateTimeOffset? UpdatedAtUtc { get; protected set; }

    public Guid? UpdatedByUserId { get; protected set; }
}
