using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Domain;
using NodaTime;

namespace Narthex.Application.Groups;

/// <summary>
/// Read-side projections shared by the groups list and the group overview: the soonest upcoming occurrence per
/// group, the attending count for it, and the most recent cancellation. Occurrences link to their group through
/// <see cref="Gathering"/>, and every query runs under the tenant filter, so nothing crosses a workspace. When
/// the gatherings/RSVP verticals have not produced data yet, these return null / zero rather than failing.
/// </summary>
internal static class GroupProjections
{
    /// <summary>The earliest scheduled, still-upcoming occurrence for each of the given groups, keyed by group id.</summary>
    public static async Task<IReadOnlyDictionary<Guid, NextOccurrence>> NextOccurrencesAsync(
        IAppDbContext db,
        IReadOnlyCollection<Guid> groupIds,
        Instant now,
        CancellationToken cancellationToken)
    {
        if (groupIds.Count == 0)
        {
            return new Dictionary<Guid, NextOccurrence>();
        }

        var rows = await (
            from occurrence in db.GatheringOccurrences
            join gathering in db.Gatherings on occurrence.GatheringId equals gathering.Id
            where groupIds.Contains(gathering.GroupId)
                  && occurrence.Status == OccurrenceStatus.Scheduled
                  && occurrence.OccursOnUtc >= now
            orderby occurrence.OccursOnUtc
            select new
            {
                gathering.GroupId,
                OccurrenceId = occurrence.Id,
                occurrence.OccursOnUtc,
                gathering.Timezone,
            }).ToListAsync(cancellationToken);

        // Rows are globally ordered by OccursOnUtc; LINQ GroupBy preserves order, so First() is each group's earliest.
        return rows
            .GroupBy(r => r.GroupId)
            .ToDictionary(
                group => group.Key,
                group =>
                {
                    var first = group.First();
                    return new NextOccurrence(
                        first.OccurrenceId,
                        first.OccursOnUtc.ToDateTimeOffset(),
                        FormatLocalLabel(first.OccursOnUtc, first.Timezone));
                });
    }

    /// <summary>How many members have RSVP'd Attending to the given occurrence (0 when there is no next occurrence).</summary>
    public static async Task<int> AttendingCountAsync(
        IAppDbContext db,
        Guid? occurrenceId,
        CancellationToken cancellationToken)
    {
        if (occurrenceId is null)
        {
            return 0;
        }

        return await db.Rsvps
            .CountAsync(r => r.OccurrenceId == occurrenceId.Value && r.Response == RsvpResponse.Attending, cancellationToken);
    }

    /// <summary>The most recently scheduled cancelled occurrence for the group, or null if none is cancelled.</summary>
    public static async Task<RecentCancellation?> RecentCancellationAsync(
        IAppDbContext db,
        Guid groupId,
        CancellationToken cancellationToken)
    {
        var row = await (
            from occurrence in db.GatheringOccurrences
            join gathering in db.Gatherings on occurrence.GatheringId equals gathering.Id
            where gathering.GroupId == groupId
                  && occurrence.Status == OccurrenceStatus.Cancelled
            orderby occurrence.OccursOnUtc descending
            select new
            {
                occurrence.OccursOnUtc,
                gathering.Timezone,
                occurrence.CancellationNote,
            }).FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        return new RecentCancellation(FormatLocalLabel(row.OccursOnUtc, row.Timezone), row.CancellationNote ?? string.Empty);
    }

    private static string FormatLocalLabel(Instant instant, string timezone)
    {
        var local = instant.InZone(IanaTimezone.Resolve(timezone)).LocalDateTime;
        var clockTime = new DateTime(local.Year, local.Month, local.Day, local.Hour, local.Minute, 0, DateTimeKind.Unspecified);
        return clockTime.ToString("ddd, MMM d '·' h:mm tt", CultureInfo.InvariantCulture);
    }
}
