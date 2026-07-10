using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class RsvpConfiguration : IEntityTypeConfiguration<Rsvp>
{
    public void Configure(EntityTypeBuilder<Rsvp> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.OccurrenceId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Response).HasConversion<string>().HasMaxLength(16);

        // Exactly one response row per member per occurrence (L2-018 c2).
        builder.HasIndex(x => new { x.OccurrenceId, x.UserId }).IsUnique();
        builder.HasIndex(x => x.WorkspaceId);
    }
}
