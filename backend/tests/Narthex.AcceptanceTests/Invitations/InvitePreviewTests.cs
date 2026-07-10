// Traces to: L2-009, L2-008, L2-035
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Narthex.AcceptanceTests.Fixtures;
using Narthex.AcceptanceTests.Support;
using Xunit;

namespace Narthex.AcceptanceTests.Invitations;

/// <summary>
/// Anonymous invite preview (contract route 13): the sanctioned cross-tenant read served over the
/// <c>narthex_system</c> connection. A valid link exposes the group name and schedule label and nothing else
/// (L2-009 c1); invalid and rotated tokens both return the identical generic 404 that names no group
/// (L2-008 c3, L2-035).
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class InvitePreviewTests
{
    private readonly PostgresFixture _fixture;

    public InvitePreviewTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Valid_link_previews_group_name_and_schedule_only_without_authentication()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);

        using var factory = _fixture.WithSystemConnection();
        using var steward = ApiFlows.AuthedClient(factory, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward, "Dawn Prayer");
        var token = TestData.ExtractToken(created.InviteUrl);

        // Anonymous client: no Authorization header at all.
        using var anon = factory.CreateClient();
        using var response = await anon.GetAsync($"/api/invitations/{token}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var preview = await response.Content.ReadFromJsonAsync<InvitePreviewResponse>();
        Assert.Equal("Dawn Prayer", preview!.GroupName);
        Assert.False(string.IsNullOrWhiteSpace(preview.ScheduleLabel));

        // Nothing beyond the two allowed fields is present on the wire (L2-009 c1).
        var raw = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(raw);
        var propertyNames = document.RootElement.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();
        Assert.Equal(new[] { "groupName", "scheduleLabel" }, propertyNames);
    }

    [SkippableFact]
    public async Task Invalid_and_rotated_tokens_return_the_identical_generic_404()
    {
        Skip.IfNot(_fixture.DockerAvailable, _fixture.SkipReason);

        var workspaceId = await TestData.SeedWorkspaceAsync(_fixture);
        var stewardId = await TestData.SeedUserAsync(_fixture);

        using var factory = _fixture.WithSystemConnection();
        using var steward = ApiFlows.AuthedClient(factory, stewardId, workspaceId);
        var created = await ApiFlows.CreateGroupAsync(steward);
        var oldToken = TestData.ExtractToken(created.InviteUrl);

        using (var rotate = await steward.PostAsync($"/api/groups/{created.GroupId}/invitations", null))
        {
            rotate.EnsureSuccessStatusCode();
        }

        using var anon = factory.CreateClient();
        using var rotatedResponse = await anon.GetAsync($"/api/invitations/{oldToken}");
        using var unknownResponse = await anon.GetAsync($"/api/invitations/this-token-never-existed");

        Assert.Equal(HttpStatusCode.NotFound, rotatedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownResponse.StatusCode);

        var rotatedBody = await rotatedResponse.Content.ReadFromJsonAsync<ErrorResponse>();
        var unknownBody = await unknownResponse.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal(unknownBody!.Message, rotatedBody!.Message);
    }
}
