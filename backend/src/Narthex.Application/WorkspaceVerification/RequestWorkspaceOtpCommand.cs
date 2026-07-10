using MediatR;

namespace Narthex.Application.WorkspaceVerification;

/// <summary>Requests a work-email verification OTP (L2-004). The code is the only mail ever sent to the work address (L2-028).</summary>
public sealed record RequestWorkspaceOtpCommand(string WorkEmail) : IRequest;
