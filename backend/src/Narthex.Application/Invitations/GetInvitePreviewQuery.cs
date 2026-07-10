using MediatR;

namespace Narthex.Application.Invitations;

/// <summary>
/// Anonymous invite preview by raw token (contract route 13). Returns null for any token that does not resolve
/// to an active link, which the API renders as the identical non-leaky 404 (L2-009, L2-035).
/// </summary>
public sealed record GetInvitePreviewQuery(string Token) : IRequest<InvitePreview?>;
