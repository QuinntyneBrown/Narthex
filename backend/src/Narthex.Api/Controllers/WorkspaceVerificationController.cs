using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Narthex.Api.Contracts;
using Narthex.Api.RateLimiting;
using Narthex.Application.Auth;
using Narthex.Application.WorkspaceVerification;

namespace Narthex.Api.Controllers;

/// <summary>Work-email OTP verification with implicit workspace provisioning (routes 6-7, L2-004/005). Requires an authenticated user.</summary>
[ApiController]
[Route("api/workspaces")]
[Authorize]
public sealed class WorkspaceVerificationController : ControllerBase
{
    private readonly ISender _mediator;

    public WorkspaceVerificationController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("verify")]
    [EnableRateLimiting(OtpRateLimiting.PolicyName)]
    public async Task<IActionResult> Verify([FromBody] VerifyWorkspaceRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RequestWorkspaceOtpCommand(request.WorkEmail), cancellationToken);
        return Accepted();
    }

    [HttpPost("verify/confirm")]
    public async Task<ActionResult<AuthResult>> Confirm([FromBody] ConfirmWorkspaceRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmWorkspaceOtpCommand(request.WorkEmail, request.Code), cancellationToken);
        return Ok(result);
    }
}
