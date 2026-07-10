using MediatR;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.WorkspaceVerification;

/// <summary>
/// Issues and emails a work-email verification OTP to the work address. This is the only message the system
/// ever sends to a work-domain address (L2-004 c1, L2-028).
/// </summary>
public sealed class RequestWorkspaceOtpCommandHandler : IRequestHandler<RequestWorkspaceOtpCommand>
{
    private readonly IOtpService _otpService;

    public RequestWorkspaceOtpCommandHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public Task Handle(RequestWorkspaceOtpCommand request, CancellationToken cancellationToken) =>
        _otpService.IssueAsync(OtpPurpose.WorkspaceVerification, request.WorkEmail, cancellationToken);
}
