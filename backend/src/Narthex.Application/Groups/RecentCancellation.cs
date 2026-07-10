namespace Narthex.Application.Groups;

/// <summary>The most recent cancelled occurrence for a group, surfaced on the overview so members see it and the
/// Steward's note (L2-019 c4). Null when nothing has been cancelled.</summary>
public sealed record RecentCancellation(string LocalLabel, string Note);
