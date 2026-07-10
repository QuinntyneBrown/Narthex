using MediatR;

namespace Narthex.Application.Groups;

/// <summary>
/// Lists the calling user's own groups — their active memberships only, never a workspace-wide listing
/// (contract route 8; decision D6: groups are unlisted, no discovery).
/// </summary>
public sealed record ListMyGroupsQuery : IRequest<IReadOnlyList<GroupSummary>>;
