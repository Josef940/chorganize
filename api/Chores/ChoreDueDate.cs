using Chorganize.Api.Database.EntityEnums;

namespace Chorganize.Api.Chores;

public static class ChoreDueDate
{
    private const int DaysPerWeek = 7;

    public static DateOnly? Calculate(DateOnly? lastCompletedOn, int intervalCount, IntervalUnit intervalUnit)
    {
        if (!lastCompletedOn.HasValue)
        {
            return null;
        }

        switch (intervalUnit)
        {
            case IntervalUnit.Days:
                return lastCompletedOn.Value.AddDays(intervalCount);
            case IntervalUnit.Weeks:
                return lastCompletedOn.Value.AddDays(intervalCount * DaysPerWeek);
            case IntervalUnit.Months:
                return lastCompletedOn.Value.AddMonths(intervalCount);
            default:
                throw new ArgumentOutOfRangeException(nameof(intervalUnit), intervalUnit, "Unknown interval unit.");
        }
    }
}
