using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Narthex.Api.Contracts;
using Narthex.Application.Abstractions;
using Narthex.Application.Groups;

namespace Narthex.Api.Controllers;

/// <summary>
/// Groups endpoints (contract routes 8–11). Every action requires authentication; the list and create actions
/// additionally require a workspace-verified caller (a <c>workspace_id</c> claim), enforced here. Membership and
/// role checks for a specific group live in the handlers, which return the non-leaky outcome.
/// </summary>
[ApiController]
[Authorize]
[Route("api/groups")]
public sealed class GroupsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITenantContext _tenantContext;

    public GroupsController(IMediator mediator, ITenantContext tenantContext)
    {
        _mediator = mediator;
        _tenantContext = tenantContext;
    }

    /// <summary>The caller's own groups — active memberships only, never a workspace-wide listing (route 8, D6).</summary>
    [HttpGet("/api/workspaces/me/groups")]
    public async Task<IActionResult> ListMyGroups(CancellationToken cancellationToken)
    {
        if (_tenantContext.WorkspaceId is null)
        {
            return NonLeakyResults.Forbidden(HttpContext);
        }

        var groups = await _mediator.Send(new ListMyGroupsQuery(), cancellationToken);
        return Ok(groups);
    }

    /// <summary>Creates a group; the creator becomes its Steward and receives the invite link (route 9, L2-007).</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupRequest request, CancellationToken cancellationToken)
    {
        if (_tenantContext.WorkspaceId is null)
        {
            return NonLeakyResults.Forbidden(HttpContext);
        }

        // request.FirstGathering is accepted but not composed here (see CreateGroupCommandHandler TODO, L2-007 c2).
        var created = await _mediator.Send(
            new CreateGroupCommand(request.Name ?? string.Empty, request.Timezone ?? string.Empty),
            cancellationToken);

        return Created($"/api/groups/{created.GroupId}", created);
    }

    /// <summary>Minimal group overview for an active member (route 10).</summary>
    [HttpGet("{groupId:guid}")]
    public async Task<IActionResult> Overview(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetGroupOverviewQuery(groupId), cancellationToken);
        return NonLeakyResults.ToActionResult(result, HttpContext);
    }

    /// <summary>Updates a group's name and timezone; Steward-only (route 11).</summary>
    [HttpPut("{groupId:guid}")]
    public async Task<IActionResult> Update(
        Guid groupId,
        [FromBody] UpdateGroupRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new UpdateGroupCommand(groupId, request.Name ?? string.Empty, request.Timezone ?? string.Empty),
            cancellationToken);

        return NonLeakyResults.ToActionResult(result, HttpContext);
    }
}
