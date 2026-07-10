using MediatR;

namespace Narthex.Application.Auth;

/// <summary>Confirms a sign-in OTP and establishes a session (L2-001 c2).</summary>
public sealed record ConfirmSignInOtpCommand(string Email, string Code) : IRequest<AuthResult>;
