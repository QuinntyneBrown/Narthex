namespace Narthex.Application.Invitations;

/// <summary>The group the caller joined (or already belonged to) after accepting an invite (contract route 14 response <c>{ groupId }</c>).</summary>
public sealed record AcceptInviteResult(Guid GroupId);
