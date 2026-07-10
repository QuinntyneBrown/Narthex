using Microsoft.EntityFrameworkCore;
using Narthex.Domain;

namespace Narthex.Application.Abstractions;

/// <summary>
/// The application's view of the persistence context. Handlers depend on this abstraction rather than the
/// concrete <c>AppDbContext</c>, keeping the Application layer free of an Infrastructure reference. The
/// tenant global query filter and the WorkspaceId write-stamping are applied by the implementation, so every
/// query and save through this interface is already tenant-scoped (L2-023).
/// </summary>
public interface IAppDbContext : IAsyncDisposable
{
    DbSet<Workspace> Workspaces { get; }

    DbSet<User> Users { get; }

    DbSet<WorkspaceMembership> WorkspaceMemberships { get; }

    DbSet<Group> Groups { get; }

    DbSet<GroupMembership> GroupMemberships { get; }

    DbSet<Gathering> Gatherings { get; }

    DbSet<GatheringOccurrence> GatheringOccurrences { get; }

    DbSet<Rsvp> Rsvps { get; }

    DbSet<InviteLink> InviteLinks { get; }

    DbSet<OtpChallenge> OtpChallenges { get; }

    DbSet<AuditEvent> AuditEvents { get; }

    DbSet<UserConsent> UserConsents { get; }

    DbSet<ReminderDispatch> ReminderDispatches { get; }

    DbSet<NotificationPreference> NotificationPreferences { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
