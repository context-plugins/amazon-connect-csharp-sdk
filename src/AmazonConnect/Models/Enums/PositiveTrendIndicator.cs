using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// How an increase in the metric value should be interpreted. Valid values: POSITIVE, NEUTRAL, NEGATIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PositiveTrendIndicator>))]
public sealed class PositiveTrendIndicator : OpenStringEnum<PositiveTrendIndicator>
{
    private PositiveTrendIndicator(string value) : base(value)
    {
    }

    public static readonly PositiveTrendIndicator Positive = new("POSITIVE");

    public static readonly PositiveTrendIndicator Negative = new("NEGATIVE");

    public static readonly PositiveTrendIndicator Neutral = new("NEUTRAL");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNegative,
        Func<TResult> onNeutral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Negative => onNegative(),
            _ when this == Neutral => onNeutral(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNegative, Action onNeutral, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Negative) onNegative();
        else if (this == Neutral) onNeutral();
        else otherwise(Value);
    }
}
