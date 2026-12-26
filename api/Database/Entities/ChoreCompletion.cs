namespace Chorganize.Api.Database.Entities;

public class ChoreCompletion
{
    public Guid Id { get; set; }
    public Guid ChoreId { get; set; }
    public DateOnly CompletedOn { get; set; }
}
