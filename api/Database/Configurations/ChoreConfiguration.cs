using Chorganize.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chorganize.Api.Database.Configurations;

public class ChoreConfiguration : IEntityTypeConfiguration<Chore>
{
    public void Configure(EntityTypeBuilder<Chore> builder)
    {
        builder.Property(chore => chore.Name).HasMaxLength(100);
        builder.Property(chore => chore.IntervalUnit).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(chore => chore.Completions)
            .WithOne()
            .HasForeignKey(completion => completion.ChoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
