using System.ComponentModel;
using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public record ChoreResponse(
    [property: Description("The unique ID of the chore.")]
    Guid Id,
    [property: Description("What needs to be done.")]
    string Name,
    [property: Description("How many interval units there are between each time.")]
    int IntervalCount,
    [property: Description("The unit that intervalCount is counted in.")]
    IntervalUnit IntervalUnit,
    [property: Description("The date the chore was last completed, or null if it has never been completed.")]
    DateOnly? LastCompletedOn,
    [property: Description("The date the chore is due, or null if it has never been completed and is due now.")]
    DateOnly? DueOn);
