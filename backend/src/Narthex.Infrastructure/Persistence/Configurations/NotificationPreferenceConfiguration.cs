using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.FifteenMinutesBeforeEnabled).HasDefaultValue(true);
        builder.Property(x => x.TwelveHoursBeforeEnabled).HasDefaultValue(false);

        builder.HasIndex(x => x.UserId).IsUnique();
    }
}
