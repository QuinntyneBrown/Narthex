using MediatR;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.Auth;

/// <summary>
/// Issues and emails a sign-in OTP. The response is uniform regardless of whether an account exists — the
/// account is found or created at confirm time — so it never reveals account existence (L2-001, L2-033 c5).
/// </summary>
public sealed class RequestSignInOtpCommandHandler : IRequestHandler<RequestSignInOtpCommand>
{
    private readonly IOtpService _otpService;

    public RequestSignInOtpCommandHandler(IOtpService otpService)
    {
        _otpService = otpService;
    }

    public Task Handle(RequestSignInOtpCommand request, CancellationToken cancellationToken) =>
        _otpService.IssueAsync(OtpPurpose.SignIn, request.Email, cancellationToken);
}
