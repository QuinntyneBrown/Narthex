namespace Narthex.Application.Account;

/// <summary>
/// The signed-in user's profile (per docs/api-contract.md). The workplace is described only by its domain and
/// verification date — never the work address itself (L2-006 c3).
/// </summary>
public sealed record UserProfileDto(
    string? DisplayName,
    string? NotificationEmail,
    string? Timezone,
    string? WorkspaceDomain,
    DateTimeOffset? WorkspaceVerifiedOnUtc);
