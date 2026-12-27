using System.ComponentModel.DataAnnotations;

namespace Chorganize.Api.Chores;

[AttributeUsage(AttributeTargets.Property)]
public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute()
        : base("The field {0} can't be in the future.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not DateOnly date)
        {
            return true;
        }

        // The user's time zone can be a day ahead of UTC.
        var latestAllowedDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        return date <= latestAllowedDate;
    }
}
