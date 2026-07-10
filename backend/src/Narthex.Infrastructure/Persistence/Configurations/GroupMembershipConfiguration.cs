using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class GroupMembershipConfiguration : IEntityTypeConfiguration<GroupMembership>
{
    public void Configure(EntityTypeBuilder<GroupMembership> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.GroupId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);

        // One membership per user per group.
        builder.HasIndex(x => new { x.GroupId, x.UserId }).IsUnique();
        builder.HasIndex(x => x.WorkspaceId);
    }
}
