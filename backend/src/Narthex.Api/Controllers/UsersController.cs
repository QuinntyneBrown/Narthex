using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Narthex.Api.Contracts;
using Narthex.Application.Account;
using Narthex.Application.Auth;

namespace Narthex.Api.Controllers;

/// <summary>Onboarding profile and personal notification address (routes 3-5, L2-003/027). Requires an authenticated user.</summary>
[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly ISender _mediator;

    public UsersController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> Me(CancellationToken cancellationToken)
    {
        var profile = await _mediator.Send(new GetUserProfileQuery(), cancellationToken);
        return Ok(profile);
    }

    [HttpPost("me/profile")]
    public async Task<ActionResult<AuthResult>> CompleteProfile(
        [FromBody] CompleteProfileRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CompleteProfileCommand(
                request.DisplayName,
                request.NotificationEmail,
                request.Timezone,
                request.ConsentAccepted,
                request.ConsentVersion),
            cancellationToken);
        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserProfileDto>> Update(
        [FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await _mediator.Send(
            new UpdateProfileCommand(request.DisplayName, request.NotificationEmail, request.Timezone),
            cancellationToken);
        return Ok(profile);
    }
}
