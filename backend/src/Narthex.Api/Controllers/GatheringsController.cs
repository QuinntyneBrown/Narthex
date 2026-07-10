using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Narthex.Api.Contracts;
using Narthex.Application.Gatherings;

namespace Narthex.Api.Controllers;

/// <summary>
/// Gathering authoring (route 19). Requires an authenticated user; the Steward-only rule and the group's
/// visibility to the caller are enforced server-side in the handler (L2-014 c6, L2-032). A member who is not a
/// Steward gets a 403; a caller who cannot see the group gets the generic non-leaky 404, indistinguishable
/// from a nonexistent or cross-workspace group (L2-035).
/// </summary>
[ApiController]
[Authorize]
[Route("api/groups/{groupId:guid}/gatherings")]
public sealed class GatheringsController : ControllerBase
{
    private readonly ISender _sender;

    public GatheringsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid groupId,
        [FromBody] CreateGatheringRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateGatheringCommand
        {
            GroupId = groupId,
            Title = request.Title,
            RecurrencePreset = request.RecurrencePreset ?? string.Empty,
            ByDay = request.ByDay,
            Rrule = request.Rrule,
            FirstDate = request.FirstDate ?? string.Empty,
            StartTimeLocal = request.StartTimeLocal ?? string.Empty,
            Timezone = request.Timezone,
            DurationMinutes = request.DurationMinutes,
            LocationType = request.LocationType ?? string.Empty,
            Room = request.Room,
            MeetingUrl = request.MeetingUrl,
        };

        try
        {
            var gathering = await _sender.Send(command, cancellationToken);
            return Created($"/api/groups/{groupId}/gatherings/{gathering.GatheringId}", gathering);
        }
        catch (StewardRoleRequiredException)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                correlationId = HttpContext.TraceIdentifier,
                message = "You do not have permission to perform this action.",
            });
        }
        catch (GatheringGroupNotFoundException)
        {
            return StatusCode(StatusCodes.Status404NotFound, new
            {
                correlationId = HttpContext.TraceIdentifier,
                message = "This page isn't available.",
            });
        }
    }
}
