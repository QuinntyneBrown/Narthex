using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// An authority-only audit record: join, remove, promote, invite-rotate (L2-029). Content access is never
/// recorded. Actor and subject references are nullable so account erasure can dissociate them while
/// retaining the event for group history (L2-030 c4).
/// </summary>
public sealed class AuditEvent : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    /// <summary>The user who performed the action. Nulled on erasure so it no longer resolves to personal data.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>The user the action was performed on (for member events). Nulled on erasure.</summary>
    public Guid? SubjectUserId { get; set; }

    /// <summary>The group the event pertains to.</summary>
    public Guid? GroupId { get; set; }

    public AuditEventType EventType { get; set; }

    public Instant OccurredOnUtc { get; set; }
}
