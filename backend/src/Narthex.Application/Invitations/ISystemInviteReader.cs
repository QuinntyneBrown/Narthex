namespace Narthex.Application.Invitations;

/// <summary>
/// Reads an active invite (by token hash) for the anonymous preview — one of the two sanctioned cross-tenant
/// paths. It runs over the <c>narthex_system</c> (BYPASSRLS) connection and ignores the tenant query filter,
/// because an anonymous caller has no workspace context and the preview legitimately spans workspaces. Returns
/// null for any token that is unknown, rotated, or otherwise not active — the input to the non-leaky 404.
/// </summary>
public interface ISystemInviteReader
{
    Task<InvitePreviewData?> FindActiveInviteAsync(string tokenHash, CancellationToken cancellationToken);
}
