using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Narthex.AcceptanceTests.Fixtures;

namespace Narthex.AcceptanceTests.Support;

/// <summary>
/// Small helpers that arrange group state through the real HTTP API (so tests exercise the vertical end to end)
/// and build authenticated clients.
/// </summary>
public static class ApiFlows
{
    /// <summary>A client whose every request carries a bearer token for the given identity.</summary>
    public static HttpClient AuthedClient(WebApplicationFactory<Program> factory, Guid userId, Guid? workspaceId = null)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = TestAuth.Bearer(userId, workspaceId);
        return client;
    }

    /// <summary>Creates a group via <c>POST /api/groups</c> and returns the created payload (including the invite URL).</summary>
    public static async Task<GroupCreatedResponse> CreateGroupAsync(
        HttpClient client,
        string name = "Morning Prayer",
        string timezone = "America/Toronto")
    {
        using var response = await client.PostAsJsonAsync("/api/groups", new { name, timezone });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<GroupCreatedResponse>())!;
    }

    /// <summary>
    /// A factory copy that also configures the <c>narthex_system</c> (BYPASSRLS) connection string, which the
    /// anonymous invite-preview path uses for its sanctioned cross-tenant read. The base fixture only wires the
    /// RLS-subject runtime connection, so preview tests opt in here.
    /// </summary>
    public static WebApplicationFactory<Program> WithSystemConnection(this PostgresFixture fixture) =>
        fixture.Factory!.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:NarthexSystem"] = fixture.SystemConnectionString,
                })));
}
