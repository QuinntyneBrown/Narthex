using Microsoft.Extensions.Diagnostics.HealthChecks;
using Quartz;

namespace Narthex.Api.Health;

/// <summary>
/// Reports the Quartz scheduler as healthy only when it is started and not in standby, so /health reflects the
/// job scheduler's readiness (L2-041 c1).
/// </summary>
public sealed class QuartzSchedulerHealthCheck : IHealthCheck
{
    public const string Name = "scheduler";

    private readonly ISchedulerFactory _schedulerFactory;

    public QuartzSchedulerHealthCheck(ISchedulerFactory schedulerFactory)
    {
        _schedulerFactory = schedulerFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
            return scheduler.IsStarted && !scheduler.InStandbyMode
                ? HealthCheckResult.Healthy("Scheduler is started.")
                : HealthCheckResult.Unhealthy("Scheduler is not running.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Scheduler could not be reached.", exception);
        }
    }
}
