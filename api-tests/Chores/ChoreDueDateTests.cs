using Chorganize.Api.Chores;
using Chorganize.Api.Database.EntityEnums;
using Xunit;

namespace Chorganize.Api.Tests.Chores;

public class ChoreDueDateTests
{
    [Theory]
    [InlineData("2026-12-20", 5, IntervalUnit.Days, "2026-12-25")]
    [InlineData("2026-12-20", 3, IntervalUnit.Weeks, "2027-01-10")]
    [InlineData("2026-12-20", 2, IntervalUnit.Months, "2027-02-20")]
    [InlineData("2027-01-31", 1, IntervalUnit.Months, "2027-02-28")]
    [InlineData("2028-01-31", 1, IntervalUnit.Months, "2028-02-29")]
    public void A_chore_is_due_one_interval_after_it_was_last_completed(
        string lastCompletedOn,
        int intervalCount,
        IntervalUnit intervalUnit,
        string expectedDueOn)
    {
        var dueOn = ChoreDueDate.Calculate(DateOnly.Parse(lastCompletedOn), intervalCount, intervalUnit);

        Assert.Equal(DateOnly.Parse(expectedDueOn), dueOn);
    }

    [Fact]
    public void A_chore_that_was_never_completed_has_no_due_date()
    {
        var dueOn = ChoreDueDate.Calculate(null, 3, IntervalUnit.Weeks);

        Assert.Null(dueOn);
    }
}
