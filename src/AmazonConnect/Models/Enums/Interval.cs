using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The interval period provided in the API request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Interval>))]
public sealed class Interval : OpenStringEnum<Interval>
{
    private Interval(string value) : base(value)
    {
    }

    public static readonly Interval FifteenMin = new("FIFTEEN_MIN");

    public static readonly Interval ThirtyMin = new("THIRTY_MIN");

    public static readonly Interval Hour = new("HOUR");

    public static readonly Interval Day = new("DAY");

    public static readonly Interval Week = new("WEEK");

    public static readonly Interval Total = new("TOTAL");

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
