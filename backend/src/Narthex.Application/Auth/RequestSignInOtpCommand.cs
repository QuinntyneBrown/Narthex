using MediatR;

namespace Narthex.Application.Auth;

/// <summary>Requests a sign-in OTP for a personal email address (L2-001). Always accepted uniformly (202).</summary>
public sealed record RequestSignInOtpCommand(string Email) : IRequest;
