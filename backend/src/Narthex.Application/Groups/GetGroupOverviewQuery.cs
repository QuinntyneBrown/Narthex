using MediatR;

namespace Narthex.Application.Groups;

/// <summary>
/// The minimal group overview for an active member (contract route 10). A non-member — including a caller in
/// another workspace or one probing a nonexistent id — yields <see cref="OperationStatus.NotFound"/> (L2-035).
/// </summary>
public sealed record GetGroupOverviewQuery(Guid GroupId) : IRequest<OperationResult<GroupOverview>>;
