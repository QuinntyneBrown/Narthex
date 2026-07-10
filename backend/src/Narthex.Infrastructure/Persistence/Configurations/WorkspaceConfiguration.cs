using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmailDomain).IsRequired().HasMaxLength(253);
        builder.Property(x => x.DefaultTimezone).IsRequired().HasMaxLength(64);

        builder.HasIndex(x => x.EmailDomain).IsUnique();
    }
}
