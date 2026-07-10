using MediatR;
using Narthex.Application.Groups;

namespace Narthex.Application.Memberships;

/// <summary>
/// Lists a group's active members (contract route 15). Any active member may read it; a non-member is NotFound,
/// leaking nothing about the group (L2-035).
/// </summary>
public sealed record ListMembersQuery(Guid GroupId) : IRequest<OperationResult<IReadOnlyList<Member>>>;
