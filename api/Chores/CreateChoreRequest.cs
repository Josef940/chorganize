using System.ComponentModel.DataAnnotations;
using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public record CreateChoreRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Range(1, 365)]
    public required int IntervalCount { get; init; }

    [EnumDataType(typeof(IntervalUnit))]
    public required IntervalUnit IntervalUnit { get; init; }

    public DateOnly? LastCompletedOn { get; init; }
}
