namespace Narthex.Domain;

/// <summary>
/// The only auditable actions: authority and membership changes. Content access is never audited
/// anywhere (L2-029). No event type for viewing exists by design.
/// </summary>
public enum AuditEventType
{
    MemberJoined = 0,
    MemberRemoved = 1,
    MemberPromoted = 2,
    InviteRotated = 3,
}
