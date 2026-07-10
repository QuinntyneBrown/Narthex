using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Narthex.Api.Contracts;
using Narthex.Api.RateLimiting;
using Narthex.Application.Auth;

namespace Narthex.Api.Controllers;

/// <summary>Personal-email OTP sign-in (routes 1-2, L2-001). Anonymous; the request endpoint is IP rate-limited (L2-033).</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _mediator;

    public AuthController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("otp")]
    [EnableRateLimiting(OtpRateLimiting.PolicyName)]
    public async Task<IActionResult> RequestOtp([FromBody] RequestOtpRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RequestSignInOtpCommand(request.Email), cancellationToken);
        return Accepted();
    }

    [HttpPost("otp/confirm")]
    public async Task<ActionResult<AuthResult>> ConfirmOtp([FromBody] ConfirmOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmSignInOtpCommand(request.Email, request.Code), cancellationToken);
        return Ok(result);
    }
}
