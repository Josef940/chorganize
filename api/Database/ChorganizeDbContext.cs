using Microsoft.EntityFrameworkCore;

namespace Chorganize.Api.Database;

public class ChorganizeDbContext : DbContext
{
    public ChorganizeDbContext(DbContextOptions<ChorganizeDbContext> options)
        : base(options)
    {
    }
}
