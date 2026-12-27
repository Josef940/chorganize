using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public record ChoreResponse(
    Guid Id,
    string Name,
    int IntervalCount,
    IntervalUnit IntervalUnit,
    DateOnly? LastCompletedOn);
