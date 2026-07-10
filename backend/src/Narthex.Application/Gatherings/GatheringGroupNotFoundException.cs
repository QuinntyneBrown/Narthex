namespace Narthex.Application.Gatherings;

/// <summary>
/// Thrown when the target group is not visible to the caller — nonexistent, in another workspace, or one the
/// caller is not an active member of. The API maps it to the generic non-leaky 404 so these cases are
/// indistinguishable (L2-035 c1).
/// </summary>
public sealed class GatheringGroupNotFoundException : Exception
{
    public GatheringGroupNotFoundException()
        : base("The group is not available.")
    {
    }

    public GatheringGroupNotFoundException(string message)
        : base(message)
    {
    }

    public GatheringGroupNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
