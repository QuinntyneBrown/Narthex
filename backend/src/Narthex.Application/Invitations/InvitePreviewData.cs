using NodaTime;

namespace Narthex.Application.Invitations;

/// <summary>
/// The raw facts an anonymous invite preview is built from, read cross-tenant by <see cref="ISystemInviteReader"/>:
/// the group name plus — when a gathering exists — enough to render a schedule label. All fields except
/// <see cref="GroupName"/> are optional because a group may have no gathering yet.
/// </summary>
public sealed record InvitePreviewData(
    string GroupName,
    string? GatheringTitle,
    LocalTime? StartTimeLocal,
    string? Timezone);
