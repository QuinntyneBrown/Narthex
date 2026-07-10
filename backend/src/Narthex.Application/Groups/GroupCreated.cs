namespace Narthex.Application.Groups;

/// <summary>
/// The result of creating a group (contract route 9): identity, name, timezone, and the active invite URL to
/// share. <see cref="FirstGathering"/> is reserved for the first-gathering composition owned by the gatherings
/// vertical; it is always null in this vertical (the request field is accepted but not yet composed).
/// </summary>
public sealed record GroupCreated(
    Guid GroupId,
    string Name,
    string Timezone,
    string InviteUrl,
    object? FirstGathering);
