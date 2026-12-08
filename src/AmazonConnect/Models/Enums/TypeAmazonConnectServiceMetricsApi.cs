using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the filter. Valid values: METRIC_LEVEL | RESOURCE_LEVEL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonConnectServiceMetricsApi>))]
public sealed class TypeAmazonConnectServiceMetricsApi : OpenStringEnum<TypeAmazonConnectServiceMetricsApi>
{
    private TypeAmazonConnectServiceMetricsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonConnectServiceMetricsApi MetricLevel = new("METRIC_LEVEL");

    public static readonly TypeAmazonConnectServiceMetricsApi ResourceLevel = new("RESOURCE_LEVEL");

    public TResult Match<TResult>(Func<TResult> onMetricLevel,
        Func<TResult> onResourceLevel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetricLevel => onMetricLevel(),
            _ when this == ResourceLevel => onResourceLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetricLevel, Action onResourceLevel, Action<string> otherwise)
    {
        if (this == MetricLevel) onMetricLevel();
        else if (this == ResourceLevel) onResourceLevel();
        else otherwise(Value);
    }
}
