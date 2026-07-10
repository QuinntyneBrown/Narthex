using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Narthex.Application.Memberships;

namespace Narthex.Api.Controllers;

/// <summary>
/// Group member list (contract route 15). Any active member may read it; a non-member gets the generic 404
/// (L2-035). Steward-only member management (promote/remove) lands with the memberships lifecycle in week 3.
/// </summary>
[ApiController]
[Authorize]
public sealed class MembersController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("/api/groups/{groupId:guid}/members")]
    public async Task<IActionResult> List(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ListMembersQuery(groupId), cancellationToken);
        return NonLeakyResults.ToActionResult(result, HttpContext);
    }
}
