using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The day when the Identity Resolution Job should run every week.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DayOfTheWeek>))]
public sealed class DayOfTheWeek : OpenStringEnum<DayOfTheWeek>
{
    private DayOfTheWeek(string value) : base(value)
    {
    }

    public static readonly DayOfTheWeek Sunday = new("SUNDAY");

    public static readonly DayOfTheWeek Monday = new("MONDAY");

    public static readonly DayOfTheWeek Tuesday = new("TUESDAY");

    public static readonly DayOfTheWeek Wednesday = new("WEDNESDAY");

    public static readonly DayOfTheWeek Thursday = new("THURSDAY");

    public static readonly DayOfTheWeek Friday = new("FRIDAY");

    public static readonly DayOfTheWeek Saturday = new("SATURDAY");

    public TResult Match<TResult>(Func<TResult> onSunday,
        Func<TResult> onMonday,
        Func<TResult> onTuesday,
        Func<TResult> onWednesday,
        Func<TResult> onThursday,
        Func<TResult> onFriday,
        Func<TResult> onSaturday,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sunday => onSunday(),
            _ when this == Monday => onMonday(),
            _ when this == Tuesday => onTuesday(),
            _ when this == Wednesday => onWednesday(),
            _ when this == Thursday => onThursday(),
            _ when this == Friday => onFriday(),
            _ when this == Saturday => onSaturday(),
            _ => otherwise(Value)
        };

    public void Match(Action onSunday,
        Action onMonday,
        Action onTuesday,
        Action onWednesday,
        Action onThursday,
        Action onFriday,
        Action onSaturday,
        Action<string> otherwise)
    {
        if (this == Sunday) onSunday();
        else if (this == Monday) onMonday();
        else if (this == Tuesday) onTuesday();
        else if (this == Wednesday) onWednesday();
        else if (this == Thursday) onThursday();
        else if (this == Friday) onFriday();
        else if (this == Saturday) onSaturday();
        else otherwise(Value);
    }
}
