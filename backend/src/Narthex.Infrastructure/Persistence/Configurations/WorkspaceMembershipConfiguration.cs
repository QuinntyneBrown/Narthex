using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class WorkspaceMembershipConfiguration : IEntityTypeConfiguration<WorkspaceMembership>
{
    public void Configure(EntityTypeBuilder<WorkspaceMembership> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.WorkAddressHash).IsRequired().HasMaxLength(128);

        // One membership per user per workspace.
        builder.HasIndex(x => new { x.WorkspaceId, x.UserId }).IsUnique();

        // Duplicate-address prevention within a workspace, by hash only (L2-006 c2).
        builder.HasIndex(x => new { x.WorkspaceId, x.WorkAddressHash }).IsUnique();
    }
}
