using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Database.Entities;

public class Chore
{
    public Guid Id { get; set; }
    public required string UserId { get; set; }
    public required string Name { get; set; }
    public int IntervalCount { get; set; }
    public IntervalUnit IntervalUnit { get; set; }
    public List<ChoreCompletion> Completions { get; set; } = [];
}
