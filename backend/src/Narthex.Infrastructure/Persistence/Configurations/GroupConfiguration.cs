using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Timezone).IsRequired().HasMaxLength(64);
        builder.Property(x => x.CreatedByUserId).IsRequired();

        builder.HasIndex(x => x.WorkspaceId);
    }
}
