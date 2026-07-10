using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Invitations;

namespace Narthex.Infrastructure.Invitations;

/// <summary>
/// Reads an active invite for the anonymous preview over the shared cross-tenant seam
/// (<see cref="ISystemDbContextFactory"/>): the <c>narthex_system</c> BYPASSRLS connection with the EF tenant
/// filter explicitly ignored — the two mechanisms that let this one sanctioned path span workspaces (L2-024
/// carve-out). The read is filtered to active links only, so an unknown, rotated, or inactive token returns
/// null, which the API renders as the non-leaky 404.
/// </summary>
public sealed class SystemInviteReader : ISystemInviteReader
{
    private readonly ISystemDbContextFactory _dbContextFactory;

    public SystemInviteReader(ISystemDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<InvitePreviewData?> FindActiveInviteAsync(string tokenHash, CancellationToken cancellationToken)
    {
        await using var db = _dbContextFactory.CreateDbContext();

        var group = await db.InviteLinks
            .IgnoreQueryFilters()
            .Where(link => link.IsActive && link.TokenHash == tokenHash)
            .Join(
                db.Groups,
                link => link.GroupId,
                grp => grp.Id,
                (link, grp) => new { grp.Id, grp.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (group is null)
        {
            return null;
        }

        // Best-effort schedule label from the group's first active gathering; groups may have none yet.
        var gathering = await db.Gatherings
            .IgnoreQueryFilters()
            .Where(g => g.GroupId == group.Id && g.IsActive)
            .OrderBy(g => g.Id)
            .Select(g => new { g.Title, g.StartTimeLocal, g.Timezone })
            .FirstOrDefaultAsync(cancellationToken);

        return new InvitePreviewData(group.Name, gathering?.Title, gathering?.StartTimeLocal, gathering?.Timezone);
    }
}
