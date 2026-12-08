using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// IntervalPeriod: An aggregated grouping applied to request metrics. Valid IntervalPeriod values are: FIFTEEN_MIN | THIRTY_MIN | HOUR | DAY | WEEK | TOTAL. For example, if IntervalPeriod is selected THIRTY_MIN, StartTime and EndTime differs by 1 day, then Connect Customer returns 48 results in the response. Each result is aggregated by the THIRTY_MIN period. By default Connect Customer aggregates results based on the TOTAL interval period. The following list describes restrictions on StartTime and EndTime based on what IntervalPeriod is requested. FIFTEEN_MIN: The difference between StartTime an
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntervalPeriod>))]
public sealed class IntervalPeriod : OpenStringEnum<IntervalPeriod>
{
    private IntervalPeriod(string value) : base(value)
    {
    }

    public static readonly IntervalPeriod FifteenMin = new("FIFTEEN_MIN");

    public static readonly IntervalPeriod ThirtyMin = new("THIRTY_MIN");

    public static readonly IntervalPeriod Hour = new("HOUR");

    public static readonly IntervalPeriod Day = new("DAY");

    public static readonly IntervalPeriod Week = new("WEEK");

    public static readonly IntervalPeriod Total = new("TOTAL");

    public TResult Match<TResult>(Func<TResult> onFifteenMin,
        Func<TResult> onThirtyMin,
        Func<TResult> onHour,
        Func<TResult> onDay,
        Func<TResult> onWeek,
        Func<TResult> onTotal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FifteenMin => onFifteenMin(),
            _ when this == ThirtyMin => onThirtyMin(),
            _ when this == Hour => onHour(),
            _ when this == Day => onDay(),
            _ when this == Week => onWeek(),
            _ when this == Total => onTotal(),
            _ => otherwise(Value)
        };

    public void Match(Action onFifteenMin,
        Action onThirtyMin,
        Action onHour,
        Action onDay,
        Action onWeek,
        Action onTotal,
        Action<string> otherwise)
    {
        if (this == FifteenMin) onFifteenMin();
        else if (this == ThirtyMin) onThirtyMin();
        else if (this == Hour) onHour();
        else if (this == Day) onDay();
        else if (this == Week) onWeek();
        else if (this == Total) onTotal();
        else otherwise(Value);
    }
}
