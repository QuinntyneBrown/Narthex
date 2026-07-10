namespace Narthex.Application.Groups;

/// <summary>
/// The outcome of a group-scoped operation, mapped by the API to a status code. <see cref="NotFound"/> is the
/// non-leaky treatment for a resource the caller may not see (nonexistent, cross-workspace, or one they are not
/// a member of); <see cref="Forbidden"/> is for a member who lacks the required role (L2-010, L2-035).
/// </summary>
public enum OperationStatus
{
    Success = 0,
    NotFound = 1,
    Forbidden = 2,
}
