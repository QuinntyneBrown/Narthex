using MediatR;
using Narthex.Application.Auth;

namespace Narthex.Application.WorkspaceVerification;

/// <summary>Confirms a work-email OTP, provisioning/joining the workspace and re-issuing a token with workspace_id (L2-004, L2-005).</summary>
public sealed record ConfirmWorkspaceOtpCommand(string WorkEmail, string Code) : IRequest<AuthResult>;
