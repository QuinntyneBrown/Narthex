using Narthex.AcceptanceTests.Fixtures;
using Narthex.Domain;
using NodaTime;

namespace Narthex.AcceptanceTests.Support;

/// <summary>
/// Seeds base (non-tenant) rows — workspaces and users — directly through the admin connection, which bypasses
/// RLS, so acceptance tests can arrange a verified identity without walking OTP/verification. Group, membership,
/// and invite-link rows are arranged through the real HTTP API in the tests themselves, exercising the vertical
/// end to end. Every seeded id/domain/email is unique, so concurrently running tests never collide.
/// </summary>
public static class TestData
{
    public static async Task<Guid> SeedWorkspaceAsync(PostgresFixture fixture, string timezone = "America/Toronto")
    {
        var id = Guid.NewGuid();

        await using var db = fixture.CreateAdminContext(new FixedTenantContext());
        db.Workspaces.Add(new Workspace
        {
            Id = id,
            EmailDomain = $"{id:N}.example",
            DefaultTimezone = timezone,
            CreatedOnUtc = SystemClock.Instance.GetCurrentInstant(),
        });
        await db.SaveChangesAsync();

        return id;
    }

    public static async Task<Guid> SeedUserAsync(PostgresFixture fixture, string? displayName = null)
    {
        var id = Guid.NewGuid();
        var now = SystemClock.Instance.GetCurrentInstant();

        await using var db = fixture.CreateAdminContext(new FixedTenantContext());
        db.Users.Add(new User
        {
            Id = id,
            Email = $"{id:N}@personal.example",
            DisplayName = displayName,
            NotificationEmail = $"{id:N}@personal.example",
            Timezone = "America/Toronto",
            CreatedOnUtc = now,
            OnboardingCompletedOnUtc = now,
        });
        await db.SaveChangesAsync();

        return id;
    }

    /// <summary>Extracts the raw invite token (the final path segment) from an invite URL.</summary>
    public static string ExtractToken(string inviteUrl) =>
        inviteUrl.TrimEnd('/').Split('/')[^1];
}
