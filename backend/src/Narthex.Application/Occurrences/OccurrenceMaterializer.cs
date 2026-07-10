using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;
using NodaTime;
using IClock = Narthex.Application.Abstractions.IClock;

namespace Narthex.Application.Occurrences;

/// <summary>
/// Materializes <see cref="GatheringOccurrence"/> rows for a gathering over the rolling 90-day forward window
/// (L2-015). One code path serves both callers — the inline first materialization on a request-scoped context
/// and the cross-tenant Quartz job on the BYPASSRLS system context — by always reading with
/// <see cref="EntityFrameworkQueryableExtensions.IgnoreQueryFilters{TEntity}"/> plus an explicit
/// <c>WorkspaceId</c> predicate and always stamping <c>WorkspaceId</c> from the gathering. On the tenant path
/// the save-changes interceptor re-stamps the same value; on the system path there is no interceptor, so the
/// explicit stamp is what persists.
///
/// It is idempotent: occurrences are keyed by their UTC instant, so a re-run adds only what is missing and
/// never disturbs existing ids or their attached RSVPs/cancellations (c2). Deactivated gatherings get no new
/// occurrences, and future occurrences no longer produced are removed unless they carry an RSVP or a
/// cancellation (c4).
/// </summary>
public sealed class OccurrenceMaterializer
{
    private static readonly Duration Window = Duration.FromDays(90);

    private readonly IRruleExpander _expander;
    private readonly IOccurrenceTimeResolver _resolver;
    private readonly IClock _clock;

    public OccurrenceMaterializer(IRruleExpander expander, IOccurrenceTimeResolver resolver, IClock clock)
    {
        _expander = expander;
        _resolver = resolver;
        _clock = clock;
    }

    public async Task<MaterializationResult> MaterializeAsync(
        IAppDbContext db,
        Gathering gathering,
        CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        var zone = DateTimeZoneProviders.Tzdb[gathering.Timezone];
        var windowStart = now.InZone(zone).Date;
        var windowEnd = (now + Window).InZone(zone).Date;

        // Desired instants: none when the gathering is deactivated (no new occurrences, c4); otherwise the
        // RRULE dates in-window resolved to UTC per occurrence via NodaTime (the sole DST authority, L2-016).
        var desired = new Dictionary<Instant, LocalDate>();
        if (gathering.IsActive)
        {
            foreach (var date in _expander.Expand(gathering.Rrule, windowStart, windowEnd))
            {
                var instant = _resolver.ResolveToUtc(date, gathering.StartTimeLocal, gathering.Timezone);
                desired[instant] = date;
            }
        }

        var existing = await db.GatheringOccurrences
            .IgnoreQueryFilters()
            .Where(o => o.WorkspaceId == gathering.WorkspaceId && o.GatheringId == gathering.Id)
            .ToListAsync(cancellationToken);

        var existingInstants = existing.Select(o => o.OccursOnUtc).ToHashSet();

        var added = 0;
        foreach (var (instant, date) in desired)
        {
            if (existingInstants.Contains(instant))
            {
                continue;
            }

            db.GatheringOccurrences.Add(new GatheringOccurrence
            {
                Id = Guid.NewGuid(),
                WorkspaceId = gathering.WorkspaceId,
                GatheringId = gathering.Id,
                OccursOnUtc = instant,
                LocalDate = date,
                Status = OccurrenceStatus.Scheduled,
            });
            added++;
        }

        var removed = await RemoveOrphanedFutureAsync(db, gathering, now, desired, existing, cancellationToken);

        if (added > 0 || removed > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        return new MaterializationResult(added, removed);
    }

    // Removes future occurrences no longer produced by the rule (empty set when deactivated), preserving any
    // that are cancelled or carry an RSVP (c4). Past occurrences are never touched.
    private static async Task<int> RemoveOrphanedFutureAsync(
        IAppDbContext db,
        Gathering gathering,
        Instant now,
        Dictionary<Instant, LocalDate> desired,
        IReadOnlyCollection<GatheringOccurrence> existing,
        CancellationToken cancellationToken)
    {
        var candidates = existing
            .Where(o => o.OccursOnUtc > now
                        && o.Status != OccurrenceStatus.Cancelled
                        && !desired.ContainsKey(o.OccursOnUtc))
            .ToList();

        if (candidates.Count == 0)
        {
            return 0;
        }

        var candidateIds = candidates.Select(o => o.Id).ToList();
        var protectedIds = (await db.Rsvps
                .IgnoreQueryFilters()
                .Where(r => r.WorkspaceId == gathering.WorkspaceId && candidateIds.Contains(r.OccurrenceId))
                .Select(r => r.OccurrenceId)
                .Distinct()
                .ToListAsync(cancellationToken))
            .ToHashSet();

        var removed = 0;
        foreach (var candidate in candidates)
        {
            if (protectedIds.Contains(candidate.Id))
            {
                continue;
            }

            db.GatheringOccurrences.Remove(candidate);
            removed++;
        }

        return removed;
    }
}
