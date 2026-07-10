using MediatR;

namespace Narthex.Application.Groups;

/// <summary>
/// Updates a group's name and timezone (contract route 11). Steward-only: an active Member is
/// <see cref="OperationStatus.Forbidden"/>, a non-member is <see cref="OperationStatus.NotFound"/> (L2-010 c3).
/// </summary>
public sealed record UpdateGroupCommand(Guid GroupId, string Name, string Timezone)
    : IRequest<OperationResult<GroupSummary>>;
