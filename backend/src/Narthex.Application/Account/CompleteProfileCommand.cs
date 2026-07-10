using MediatR;
using Narthex.Application.Auth;

namespace Narthex.Application.Account;

/// <summary>
/// Completes onboarding: sets the profile, records express consent, and re-issues the token with
/// profile_complete = true (L2-003, L2-027).
/// </summary>
public sealed record CompleteProfileCommand(
    string DisplayName,
    string NotificationEmail,
    string Timezone,
    bool ConsentAccepted,
    string ConsentVersion) : IRequest<AuthResult>;
