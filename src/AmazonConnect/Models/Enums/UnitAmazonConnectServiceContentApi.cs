using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The updated display unit for the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitAmazonConnectServiceContentApi>))]
public sealed class UnitAmazonConnectServiceContentApi : OpenStringEnum<UnitAmazonConnectServiceContentApi>
{
    private UnitAmazonConnectServiceContentApi(string value) : base(value)
    {
    }

    public static readonly UnitAmazonConnectServiceContentApi Integer = new("INTEGER");

    public static readonly UnitAmazonConnectServiceContentApi Double = new("DOUBLE");

    public static readonly UnitAmazonConnectServiceContentApi Percent = new("PERCENT");

    public static readonly UnitAmazonConnectServiceContentApi Seconds = new("SECONDS");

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
