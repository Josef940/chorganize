using Chorganize.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chorganize.Api.Database.Configurations;

public class ChoreCompletionConfiguration : IEntityTypeConfiguration<ChoreCompletion>
{
    public void Configure(EntityTypeBuilder<ChoreCompletion> builder)
    {
        builder.HasIndex(completion => new { completion.ChoreId, completion.CompletedOn }).IsUnique();
    }
}
