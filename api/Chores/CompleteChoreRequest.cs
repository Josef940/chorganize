using System.ComponentModel;

namespace Chorganize.Api.Chores;

public record CompleteChoreRequest
{
    [Description("The date the chore was completed, usually today in the user's time zone.")]
    [NotInFuture]
    public required DateOnly CompletedOn { get; init; }
}
