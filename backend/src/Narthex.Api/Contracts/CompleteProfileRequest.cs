namespace Narthex.Api.Contracts;

/// <summary>Body of POST /api/users/me/profile.</summary>
public sealed record CompleteProfileRequest(
    string DisplayName,
    string NotificationEmail,
    string Timezone,
    bool ConsentAccepted,
    string ConsentVersion);
