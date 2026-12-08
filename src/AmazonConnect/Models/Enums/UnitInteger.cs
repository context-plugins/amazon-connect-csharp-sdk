using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The display unit for the metric's data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitInteger>))]
public sealed class UnitInteger : OpenStringEnum<UnitInteger>
{
    private UnitInteger(string value) : base(value)
    {
    }

    public static readonly UnitInteger Integer = new("INTEGER");

    public static readonly UnitInteger Double = new("DOUBLE");

    public static readonly UnitInteger Percent = new("PERCENT");

    public static readonly UnitInteger Seconds = new("SECONDS");

    public TResult Match<TResult>(Func<TResult> onInteger,
        Func<TResult> onDouble,
        Func<TResult> onPercent,
        Func<TResult> onSeconds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Integer => onInteger(),
            _ when this == Double => onDouble(),
            _ when this == Percent => onPercent(),
            _ when this == Seconds => onSeconds(),
            _ => otherwise(Value)
        };

    public void Match(Action onInteger, Action onDouble, Action onPercent, Action onSeconds, Action<string> otherwise)
    {
        if (this == Integer) onInteger();
        else if (this == Double) onDouble();
        else if (this == Percent) onPercent();
        else if (this == Seconds) onSeconds();
        else otherwise(Value);
    }
}
