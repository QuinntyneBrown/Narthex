using NodaTime;

namespace Narthex.Domain;

/// <summary>
/// A user's role and status within a group. The invariant
/// <c>count(Role == Steward &amp;&amp; Status == Active) &gt;= 1</c> holds for every group with active
/// members (L2-013).
/// </summary>
public sealed class GroupMembership : ITenantScoped
{
    public Guid Id { get; set; }

    public Guid WorkspaceId { get; set; }

    public Guid GroupId { get; set; }

    public Guid UserId { get; set; }

    public GroupRole Role { get; set; }

    public MembershipStatus Status { get; set; }

    public Instant JoinedOnUtc { get; set; }
}
