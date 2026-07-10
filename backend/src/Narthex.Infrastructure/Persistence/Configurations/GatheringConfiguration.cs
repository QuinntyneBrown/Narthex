using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class GatheringConfiguration : IEntityTypeConfiguration<Gathering>
{
    public void Configure(EntityTypeBuilder<Gathering> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.GroupId).IsRequired();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Rrule).IsRequired().HasMaxLength(512);
        builder.Property(x => x.Timezone).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Room).HasMaxLength(200);
        builder.Property(x => x.MeetingUrl).HasMaxLength(2048);
        builder.Property(x => x.LocationType).HasConversion<string>().HasMaxLength(16);

        builder.HasIndex(x => x.GroupId);
    }
}
