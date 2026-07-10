using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email).IsRequired().HasMaxLength(320);
        builder.Property(x => x.DisplayName).HasMaxLength(100);
        builder.Property(x => x.NotificationEmail).HasMaxLength(320);
        builder.Property(x => x.Timezone).HasMaxLength(64);

        builder.HasIndex(x => x.Email).IsUnique();
    }
}
