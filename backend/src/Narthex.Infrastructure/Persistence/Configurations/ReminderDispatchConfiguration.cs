using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class ReminderDispatchConfiguration : IEntityTypeConfiguration<ReminderDispatch>
{
    public void Configure(EntityTypeBuilder<ReminderDispatch> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OccurrenceId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Kind).HasConversion<string>().HasMaxLength(32);

        // Idempotency ledger: at most one delivery per member per occurrence per kind (L2-021 c3).
        builder.HasIndex(x => new { x.OccurrenceId, x.UserId, x.Kind }).IsUnique();
    }
}
