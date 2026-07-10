namespace Narthex.Domain;

/// <summary>
/// The only two roles in the system. There is deliberately no workspace-level administrator (L2-026).
/// </summary>
public enum GroupRole
{
    Member = 0,
    Steward = 1,
}
