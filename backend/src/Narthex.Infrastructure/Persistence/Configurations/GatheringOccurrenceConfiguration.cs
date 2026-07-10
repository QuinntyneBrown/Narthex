using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class GatheringOccurrenceConfiguration : IEntityTypeConfiguration<GatheringOccurrence>
{
    public void Configure(EntityTypeBuilder<GatheringOccurrence> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.GatheringId).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.CancellationNote).HasMaxLength(500);

        // Stable identity for idempotent materialization (L2-015).
        builder.HasIndex(x => new { x.GatheringId, x.OccursOnUtc }).IsUnique();
    }
}
