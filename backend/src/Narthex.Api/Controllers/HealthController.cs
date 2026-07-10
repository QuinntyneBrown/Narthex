using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Narthex.Api.Contracts;
using Narthex.Api.Health;

namespace Narthex.Api.Controllers;

/// <summary>
/// Liveness/readiness endpoint reporting the health of the database connection (via AspNetCore.HealthChecks.NpgSql)
/// and the Quartz scheduler (L2-041 c1). Returns 200 when both are healthy, 503 otherwise. Anonymous so
/// monitoring can reach it.
/// </summary>
[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    private const string DatabaseCheck = "database";

    private readonly HealthCheckService _healthCheckService;

    public HealthController(HealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var report = await _healthCheckService.CheckHealthAsync(cancellationToken);

        var response = new HealthResponse(
            ToStatus(report.Status),
            ToStatus(EntryStatus(report, DatabaseCheck)),
            ToStatus(EntryStatus(report, QuartzSchedulerHealthCheck.Name)));

        var statusCode = report.Status == HealthStatus.Healthy
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        return StatusCode(statusCode, response);
    }

    private static HealthStatus EntryStatus(HealthReport report, string name) =>
        report.Entries.TryGetValue(name, out var entry) ? entry.Status : HealthStatus.Unhealthy;

    private static string ToStatus(HealthStatus status) =>
        status == HealthStatus.Healthy ? "healthy" : "unhealthy";
}
