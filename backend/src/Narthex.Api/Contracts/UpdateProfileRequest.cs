namespace Narthex.Api.Contracts;

/// <summary>Body of PUT /api/users/me.</summary>
public sealed record UpdateProfileRequest(string DisplayName, string NotificationEmail, string Timezone);
