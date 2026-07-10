using MediatR;
using Narthex.Application.Groups;

namespace Narthex.Application.Invitations;

/// <summary>
/// Rotates a group's invite link (contract route 12). Steward-only: a Member is Forbidden, a non-member is
/// NotFound (L2-008 c4). Rotation issues a new token and invalidates the previous one immediately (L2-008 c2).
/// </summary>
public sealed record RotateInviteCommand(Guid GroupId) : IRequest<OperationResult<InviteUrl>>;
