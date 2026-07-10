namespace Narthex.Api.Contracts;

/// <summary>
/// The /health payload: overall status plus the health of the database connection and the job scheduler (L2-041 c1).
/// </summary>
public sealed record HealthResponse(string Status, string Database, string Scheduler);
