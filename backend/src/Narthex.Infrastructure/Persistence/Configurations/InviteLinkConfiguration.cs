using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class InviteLinkConfiguration : IEntityTypeConfiguration<InviteLink>
{
    public void Configure(EntityTypeBuilder<InviteLink> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.GroupId).IsRequired();
        builder.Property(x => x.TokenHash).IsRequired().HasMaxLength(128);
        builder.Property(x => x.CreatedByUserId).IsRequired();

        builder.HasIndex(x => x.TokenHash).IsUnique();

        // At most one active invite link per group (L2-008): a partial unique index over active rows only.
        builder.HasIndex(x => x.GroupId)
            .IsUnique()
            .HasFilter("\"IsActive\"");
    }
}
