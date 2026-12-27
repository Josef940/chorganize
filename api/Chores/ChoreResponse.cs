using System.ComponentModel;
using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public record ChoreResponse
{
    [Description("The unique ID of the chore.")]
    public required Guid Id { get; init; }

    [Description("What needs to be done.")]
    public required string Name { get; init; }

    [Description("How many interval units there are between each time.")]
    public required int IntervalCount { get; init; }

    [Description("The unit that intervalCount is counted in.")]
    public required IntervalUnit IntervalUnit { get; init; }

    [Description("The date the chore was last completed, or null if it has never been completed.")]
    public required DateOnly? LastCompletedOn { get; init; }

    [Description("The date the chore is due, or null if it has never been completed and is due now.")]
    public required DateOnly? DueOn { get; init; }
}
