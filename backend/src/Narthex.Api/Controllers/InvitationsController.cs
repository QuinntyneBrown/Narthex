using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Narthex.Application.Abstractions;
using Narthex.Application.Groups;
using Narthex.Application.Invitations;

namespace Narthex.Api.Controllers;

/// <summary>
/// Invitation endpoints (contract routes 12–14): Steward rotation, the anonymous preview, and the verified
/// accept. Preview is the only anonymous action; accept requires a workspace-verified caller, enforced here.
/// </summary>
[ApiController]
[Authorize]
public sealed class InvitationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITenantContext _tenantContext;

    public InvitationsController(IMediator mediator, ITenantContext tenantContext)
    {
        _mediator = mediator;
        _tenantContext = tenantContext;
    }

    /// <summary>Rotates the group's invite link; Steward-only, invalidates the previous link immediately (route 12, L2-008).</summary>
    [HttpPost("/api/groups/{groupId:guid}/invitations")]
    public async Task<IActionResult> Rotate(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RotateInviteCommand(groupId), cancellationToken);

        return result.Status switch
        {
            OperationStatus.Success => StatusCode(StatusCodes.Status201Created, result.Value),
            OperationStatus.Forbidden => NonLeakyResults.Forbidden(HttpContext),
            _ => NonLeakyResults.NotAvailable(HttpContext),
        };
    }

    /// <summary>Anonymous invite preview — group name and schedule only; unknown/rotated tokens get the generic 404 (route 13, L2-009).</summary>
    [HttpGet("/api/invitations/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> Preview(string token, CancellationToken cancellationToken)
    {
        var preview = await _mediator.Send(new GetInvitePreviewQuery(token), cancellationToken);
        return preview is null ? NonLeakyResults.NotAvailable(HttpContext) : Ok(preview);
    }

    /// <summary>Accepts an invite; joins the caller as a Member if the group is in their workspace, idempotently (route 14, L2-009).</summary>
    [HttpPost("/api/invitations/{token}/accept")]
    public async Task<IActionResult> Accept(string token, CancellationToken cancellationToken)
    {
        if (_tenantContext.WorkspaceId is null)
        {
            return NonLeakyResults.Forbidden(HttpContext);
        }

        var result = await _mediator.Send(new AcceptInviteCommand(token), cancellationToken);
        return NonLeakyResults.ToActionResult(result, HttpContext);
    }
}
