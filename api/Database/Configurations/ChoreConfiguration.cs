using Chorganize.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chorganize.Api.Database.Configurations;

public class ChoreConfiguration : IEntityTypeConfiguration<Chore>
{
    public void Configure(EntityTypeBuilder<Chore> builder)
    {
        // The ID comes from Keycloak. The OIDC standard allows up to 255 characters.
        builder.Property(chore => chore.UserId).HasMaxLength(255);
        builder.HasIndex(chore => chore.UserId);

        builder.Property(chore => chore.Name).HasMaxLength(100);
        builder.Property(chore => chore.IntervalUnit).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(chore => chore.Completions)
            .WithOne()
            .HasForeignKey(completion => completion.ChoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
