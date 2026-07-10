using MediatR;

namespace Narthex.Application.Account;

/// <summary>Edits the display name, notification email, and timezone of an already-onboarded user (L2-003 c4).</summary>
public sealed record UpdateProfileCommand(string DisplayName, string NotificationEmail, string Timezone)
    : IRequest<UserProfileDto>;
