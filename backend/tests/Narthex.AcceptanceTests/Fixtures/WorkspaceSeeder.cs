using Narthex.Domain;
using NodaTime;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Seeds two independent workspaces, each with one group and one steward membership, for tenant-isolation
/// tests. Base (non-tenant) rows are inserted via the superuser; tenant rows via the admin context with the
/// workspace set, so the interceptor stamps WorkspaceId. Unique domains/emails keep concurrent tests isolated.
/// </summary>
public static class WorkspaceSeeder
{
    public static async Task<SeededWorkspaces> SeedTwoWorkspacesAsync(PostgresFixture fixture)
    {
        var now = SystemClock.Instance.GetCurrentInstant();
        var workspaceA = Guid.NewGuid();
        var workspaceB = Guid.NewGuid();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var groupA = Guid.NewGuid();
        var groupB = Guid.NewGuid();

        await using (var context = fixture.CreateAdminContext(new FixedTenantContext()))
        {
            context.Workspaces.AddRange(
                new Workspace { Id = workspaceA, EmailDomain = $"{workspaceA:N}.example", DefaultTimezone = "America/Toronto", CreatedOnUtc = now },
                new Workspace { Id = workspaceB, EmailDomain = $"{workspaceB:N}.example", DefaultTimezone = "America/Toronto", CreatedOnUtc = now });
            context.Users.AddRange(
                new User { Id = userA, Email = $"{userA:N}@example.com", CreatedOnUtc = now },
                new User { Id = userB, Email = $"{userB:N}@example.com", CreatedOnUtc = now });
            await context.SaveChangesAsync();
        }

        await using (var context = fixture.CreateAdminContext(new FixedTenantContext(workspaceA)))
        {
            context.Groups.Add(new Group { Id = groupA, Name = "Group A", Timezone = "America/Toronto", CreatedByUserId = userA, CreatedOnUtc = now });
            context.GroupMemberships.Add(new GroupMembership { Id = Guid.NewGuid(), GroupId = groupA, UserId = userA, Role = GroupRole.Steward, Status = MembershipStatus.Active, JoinedOnUtc = now });
            await context.SaveChangesAsync();
        }

        await using (var context = fixture.CreateAdminContext(new FixedTenantContext(workspaceB)))
        {
            context.Groups.Add(new Group { Id = groupB, Name = "Group B", Timezone = "America/Toronto", CreatedByUserId = userB, CreatedOnUtc = now });
            context.GroupMemberships.Add(new GroupMembership { Id = Guid.NewGuid(), GroupId = groupB, UserId = userB, Role = GroupRole.Steward, Status = MembershipStatus.Active, JoinedOnUtc = now });
            await context.SaveChangesAsync();
        }

        return new SeededWorkspaces(workspaceA, workspaceB, groupA, groupB);
    }
}
