using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The statistic for the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticAmazonConnectServiceMetricsApi>))]
public sealed class StatisticAmazonConnectServiceMetricsApi : OpenStringEnum<StatisticAmazonConnectServiceMetricsApi>
{
    private StatisticAmazonConnectServiceMetricsApi(string value) : base(value)
    {
    }

    public static readonly StatisticAmazonConnectServiceMetricsApi Sum = new("SUM");

    public static readonly StatisticAmazonConnectServiceMetricsApi Max = new("MAX");

    public static readonly StatisticAmazonConnectServiceMetricsApi Avg = new("AVG");

    public TResult Match<TResult>(Func<TResult> onSum,
        Func<TResult> onMax,
        Func<TResult> onAvg,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sum => onSum(),
            _ when this == Max => onMax(),
            _ when this == Avg => onAvg(),
            _ => otherwise(Value)
        };

    public void Match(Action onSum, Action onMax, Action onAvg, Action<string> otherwise)
    {
        if (this == Sum) onSum();
        else if (this == Max) onMax();
        else if (this == Avg) onAvg();
        else otherwise(Value);
    }
}
