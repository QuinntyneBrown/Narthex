using MediatR;
using Narthex.Application.Groups;

namespace Narthex.Application.Invitations;

/// <summary>
/// Accepts an invite by raw token (contract route 14). Creates an active Member membership when the token's
/// group is in the caller's workspace; a token for another workspace or an invalid token is NotFound, identical
/// and non-leaky (L2-009 c4, L2-025). Idempotent for an existing active member.
/// </summary>
public sealed record AcceptInviteCommand(string Token) : IRequest<OperationResult<AcceptInviteResult>>;
