using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Narthex.Domain;

namespace Narthex.Infrastructure.Persistence.Configurations;

public sealed class OtpChallengeConfiguration : IEntityTypeConfiguration<OtpChallenge>
{
    public void Configure(EntityTypeBuilder<OtpChallenge> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Purpose).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.DestinationHash).IsRequired().HasMaxLength(128);
        builder.Property(x => x.CodeHash).IsRequired().HasMaxLength(128);

        // Outstanding-challenge lookup by destination + purpose.
        builder.HasIndex(x => new { x.DestinationHash, x.Purpose });
    }
}
