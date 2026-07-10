using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Narthex.Application.Abstractions;
using Narthex.Application.Occurrences;
using Quartz;

namespace Narthex.Infrastructure.Jobs;

/// <summary>
/// Hourly Quartz job that keeps every gathering's occurrences materialized over the rolling 90-day window
/// (L2-015). It runs on the BYPASSRLS <c>narthex_system</c> connection via <see cref="ISystemDbContextFactory"/>
/// and reads across all workspaces with <c>IgnoreQueryFilters()</c> — under the RLS-subject runtime role it
/// would silently see zero rows, so "reminders never send" would be the staging failure mode. It is idempotent
/// (re-runs create no duplicate occurrences and never change existing ids, L2-015 c2/c4) and emits one
/// structured log line per run with duration and item counts, and no personal data (L2-041 c2).
/// </summary>
[DisallowConcurrentExecution]
public sealed class OccurrenceMaterializationJob : IJob
{
    public const string JobName = "occurrence-materialization";

    private readonly ISystemDbContextFactory _dbContextFactory;
    private readonly OccurrenceMaterializer _materializer;
    private readonly ILogger<OccurrenceMaterializationJob> _logger;

    public OccurrenceMaterializationJob(
        ISystemDbContextFactory dbContextFactory,
        OccurrenceMaterializer materializer,
        ILogger<OccurrenceMaterializationJob> logger)
    {
        _dbContextFactory = dbContextFactory;
        _materializer = materializer;
        _logger = logger;
    }

    public Task Execute(IJobExecutionContext context) => RunAsync(context.CancellationToken);

    /// <summary>The job body, exposed directly so it can be driven deterministically from tests.</summary>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var gatheringCount = 0;
        var added = 0;
        var removed = 0;

        try
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var gatherings = await db.Gatherings.IgnoreQueryFilters().ToListAsync(cancellationToken);

            foreach (var gathering in gatherings)
            {
                var result = await _materializer.MaterializeAsync(db, gathering, cancellationToken);
                gatheringCount++;
                added += result.Added;
                removed += result.Removed;
            }

            stopwatch.Stop();
            _logger.LogInformation(
                "Job {JobName} completed in {DurationMs}ms: {GatheringCount} gatherings, {Added} added, {Removed} removed.",
                JobName, stopwatch.ElapsedMilliseconds, gatheringCount, added, removed);
        }
        catch (Exception exception)
        {
            stopwatch.Stop();
            _logger.LogError(
                exception,
                "Job {JobName} failed after {DurationMs}ms having processed {GatheringCount} gatherings.",
                JobName, stopwatch.ElapsedMilliseconds, gatheringCount);
            throw;
        }
    }
}
