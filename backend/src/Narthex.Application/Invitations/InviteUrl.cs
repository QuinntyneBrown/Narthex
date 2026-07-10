namespace Narthex.Application.Invitations;

/// <summary>The shareable URL of a group's active invite link (contract route 12 response <c>{ url }</c>).</summary>
public sealed record InviteUrl(string Url);
