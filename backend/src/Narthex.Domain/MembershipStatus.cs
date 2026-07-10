namespace Narthex.Domain;

/// <summary>
/// Lifecycle of a <see cref="GroupMembership"/>. The last-steward invariant is expressed over
/// <c>Role == Steward &amp;&amp; Status == Active</c> (L2-013).
/// </summary>
public enum MembershipStatus
{
    Active = 0,
    Inactive = 1,
}
