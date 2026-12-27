using Chorganize.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chorganize.Api.Database;

public class ChorganizeDbContext : DbContext
{
    public ChorganizeDbContext(DbContextOptions<ChorganizeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chore> Chores => Set<Chore>();
    public DbSet<ChoreCompletion> ChoreCompletions => Set<ChoreCompletion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChorganizeDbContext).Assembly);
    }
}
