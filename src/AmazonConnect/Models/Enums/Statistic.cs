using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The aggregation operation to perform for the calculated attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Statistic>))]
public sealed class Statistic : OpenStringEnum<Statistic>
{
    private Statistic(string value) : base(value)
    {
    }

    public static readonly Statistic FirstOccurrence = new("FIRST_OCCURRENCE");

    public static readonly Statistic LastOccurrence = new("LAST_OCCURRENCE");

    public static readonly Statistic Count = new("COUNT");

    public static readonly Statistic Sum = new("SUM");

    public static readonly Statistic Minimum = new("MINIMUM");

    public static readonly Statistic Maximum = new("MAXIMUM");

    public static readonly Statistic Average = new("AVERAGE");

    public static readonly Statistic MaxOccurrence = new("MAX_OCCURRENCE");

    public static readonly Statistic RecentOccurrences = new("RECENT_OCCURRENCES");

    public TResult Match<TResult>(Func<TResult> onFirstOccurrence,
        Func<TResult> onLastOccurrence,
        Func<TResult> onCount,
        Func<TResult> onSum,
        Func<TResult> onMinimum,
        Func<TResult> onMaximum,
        Func<TResult> onAverage,
        Func<TResult> onMaxOccurrence,
        Func<TResult> onRecentOccurrences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FirstOccurrence => onFirstOccurrence(),
            _ when this == LastOccurrence => onLastOccurrence(),
            _ when this == Count => onCount(),
            _ when this == Sum => onSum(),
            _ when this == Minimum => onMinimum(),
            _ when this == Maximum => onMaximum(),
            _ when this == Average => onAverage(),
            _ when this == MaxOccurrence => onMaxOccurrence(),
            _ when this == RecentOccurrences => onRecentOccurrences(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirstOccurrence,
        Action onLastOccurrence,
        Action onCount,
        Action onSum,
        Action onMinimum,
        Action onMaximum,
        Action onAverage,
        Action onMaxOccurrence,
        Action onRecentOccurrences,
        Action<string> otherwise)
    {
        if (this == FirstOccurrence) onFirstOccurrence();
        else if (this == LastOccurrence) onLastOccurrence();
        else if (this == Count) onCount();
        else if (this == Sum) onSum();
        else if (this == Minimum) onMinimum();
        else if (this == Maximum) onMaximum();
        else if (this == Average) onAverage();
        else if (this == MaxOccurrence) onMaxOccurrence();
        else if (this == RecentOccurrences) onRecentOccurrences();
        else otherwise(Value);
    }
}
