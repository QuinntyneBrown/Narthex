using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkspaceId).IsRequired();
        builder.Property(x => x.EventType).HasConversion<string>().HasMaxLength(32);

        // Actor/subject are optional FKs with ON DELETE SET NULL so audit rows survive account erasure while
        // no longer resolving to any personal data (L2-030 AC4). A required FK would either block the hard
        // delete or cascade away group history.
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ActorUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.SubjectUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.WorkspaceId);
        builder.HasIndex(x => x.GroupId);
    }
}
