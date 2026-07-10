// Traces to: L2-007, L2-034
using System.Net;
using System.Net.Http.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Groups;

/// <summary>
/// Group creation (contract route 9): a verified workspace member creates a group, becomes its Steward, and
/// receives the invite link; server-side validation of name and timezone; unverified callers are refused;
/// the optional first-gathering field is accepted but not yet composed (owned by the gatherings vertical).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class GroupCreationTests
{
    private readonly PostgresFixture _fixture;

    public GroupCreationTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Creator_becomes_steward_and_receives_an_invite_link()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var userId = await TestData.SeedUserAsync(_fixture, "Priya");
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId);

        using var response = await client.PostAsJsonAsync(
            "/api/groups", new { name = "Morning Prayer", timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<GroupCreatedResponse>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created!.GroupId);
        Assert.Equal("Morning Prayer", created.Name);
        Assert.Equal("America/Toronto", created.Timezone);
        Assert.False(string.IsNullOrWhiteSpace(created.InviteUrl));

        // The creator holds the Steward role and an active self-membership.
        var members = await client.GetFromJsonAsync<List<MemberResponse>>($"/api/groups/{created.GroupId}/members");
        Assert.NotNull(members);
        var self = Assert.Single(members!);
        Assert.Equal(userId, self.UserId);
        Assert.Equal("Steward", self.Role);
        Assert.True(self.IsSelf);
    }

    [SkippableFact]
    public async Task Empty_name_is_rejected_with_a_field_error()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var userId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId);

        using var response = await client.PostAsJsonAsync(
            "/api/groups", new { name = "", timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ValidationErrorResponse>();
        Assert.NotNull(body);
        Assert.Contains("name", body!.Errors.Keys);
    }

    [SkippableFact]
    public async Task Name_over_100_characters_is_rejected()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var userId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId);

        using var response = await client.PostAsJsonAsync(
            "/api/groups", new { name = new string('x', 101), timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ValidationErrorResponse>();
        Assert.Contains("name", body!.Errors.Keys);
    }

    [SkippableFact]
    public async Task Invalid_iana_timezone_is_rejected()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var userId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId);

        using var response = await client.PostAsJsonAsync(
            "/api/groups", new { name = "Morning Prayer", timezone = "Mars/Olympus_Mons" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ValidationErrorResponse>();
        Assert.Contains("timezone", body!.Errors.Keys);
    }

    [SkippableFact]
    public async Task Unverified_user_cannot_create_a_group()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var userId = await TestData.SeedUserAsync(_fixture);
        // No workspace_id claim: signed in but not workspace-verified (L2-007 c3).
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId: null);

        using var response = await client.PostAsJsonAsync(
            "/api/groups", new { name = "Morning Prayer", timezone = "America/Toronto" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [SkippableFact]
    public async Task First_gathering_field_is_accepted_but_not_yet_composed()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var userId = await TestData.SeedUserAsync(_fixture);
        using var client = ApiFlows.AuthedClient(_fixture.Factory!, userId, workspaceId);

        var payload = new
        {
            name = "Morning Prayer",
            timezone = "America/Toronto",
            firstGathering = new
            {
                title = "Morning Prayer",
                recurrencePreset = "Weekdays",
                firstDate = "2026-07-13",
                startTimeLocal = "07:40",
                timezone = "America/Toronto",
                durationMinutes = 30,
                locationType = "InPerson",
            },
        };

        using var response = await client.PostAsJsonAsync("/api/groups", payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<GroupCreatedResponse>();
        // The gatherings vertical wires first-gathering composition; for now the field is ignored.
        Assert.Null(created!.FirstGathering);
    }
}
