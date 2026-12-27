using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public record CreateChoreRequest
{
    [Description("What needs to be done, such as \"Clean bedsheets\".")]
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Description("How many interval units there are between each time, such as 3 for every 3 weeks.")]
    [Range(1, 365)]
    public required int IntervalCount { get; init; }

    [Description("The unit that intervalCount is counted in.")]
    [EnumDataType(typeof(IntervalUnit))]
    public required IntervalUnit IntervalUnit { get; init; }

    [Description("The date the chore was last completed. Leave it out if the chore is due now.")]
    [NotInFuture]
    public DateOnly? LastCompletedOn { get; init; }
}
