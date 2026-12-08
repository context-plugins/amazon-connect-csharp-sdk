using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The Unit parameter is not supported for custom metrics. The unit for the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitAmazonConnectServiceMetricsApi>))]
public sealed class UnitAmazonConnectServiceMetricsApi : OpenStringEnum<UnitAmazonConnectServiceMetricsApi>
{
    private UnitAmazonConnectServiceMetricsApi(string value) : base(value)
    {
    }

    public static readonly UnitAmazonConnectServiceMetricsApi Seconds = new("SECONDS");

    public static readonly UnitAmazonConnectServiceMetricsApi Count = new("COUNT");

    public static readonly UnitAmazonConnectServiceMetricsApi Percent = new("PERCENT");

    public TResult Match<TResult>(Func<TResult> onSeconds,
        Func<TResult> onCount,
        Func<TResult> onPercent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Count => onCount(),
            _ when this == Percent => onPercent(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds, Action onCount, Action onPercent, Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Count) onCount();
        else if (this == Percent) onPercent();
        else otherwise(Value);
    }
}
