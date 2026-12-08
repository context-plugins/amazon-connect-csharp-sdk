using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The unit of time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitAmazonConnectServiceEventTriggersApi>))]
public sealed class UnitAmazonConnectServiceEventTriggersApi : OpenStringEnum<UnitAmazonConnectServiceEventTriggersApi>
{
    private UnitAmazonConnectServiceEventTriggersApi(string value) : base(value)
    {
    }

    public static readonly UnitAmazonConnectServiceEventTriggersApi Minutes = new("MINUTES");

    public static readonly UnitAmazonConnectServiceEventTriggersApi Hours = new("HOURS");

    public static readonly UnitAmazonConnectServiceEventTriggersApi Days = new("DAYS");

    public static readonly UnitAmazonConnectServiceEventTriggersApi Weeks = new("WEEKS");

    public static readonly UnitAmazonConnectServiceEventTriggersApi Months = new("MONTHS");

    public TResult Match<TResult>(Func<TResult> onMinutes,
        Func<TResult> onHours,
        Func<TResult> onDays,
        Func<TResult> onWeeks,
        Func<TResult> onMonths,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Minutes => onMinutes(),
            _ when this == Hours => onHours(),
            _ when this == Days => onDays(),
            _ when this == Weeks => onWeeks(),
            _ when this == Months => onMonths(),
            _ => otherwise(Value)
        };

    public void Match(Action onMinutes,
        Action onHours,
        Action onDays,
        Action onWeeks,
        Action onMonths,
        Action<string> otherwise)
    {
        if (this == Minutes) onMinutes();
        else if (this == Hours) onHours();
        else if (this == Days) onDays();
        else if (this == Weeks) onWeeks();
        else if (this == Months) onMonths();
        else otherwise(Value);
    }
}
