// Traces to: L2-041
using System.Net;
using Narthex.AcceptanceTests.Fixtures;
using Xunit;

namespace Narthex.AcceptanceTests.Health;

/// <summary>
/// Exercises the API host end-to-end through the WebApplicationFactory: /health reports the database and
/// scheduler as healthy when both are up (L2-041 c1).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class HealthEndpointTests
{
    private readonly PostgresFixture _fixture;

    public HealthEndpointTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Health_reports_healthy_database_and_scheduler()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        using var client = _fixture.Factory!.CreateClient();

        using var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == HttpStatusCode.OK, $"Expected 200 but got {(int)response.StatusCode}. Body: {body}");
        Assert.Contains("\"status\":\"healthy\"", body);
        Assert.Contains("\"database\":\"healthy\"", body);
        Assert.Contains("\"scheduler\":\"healthy\"", body);
    }
}
