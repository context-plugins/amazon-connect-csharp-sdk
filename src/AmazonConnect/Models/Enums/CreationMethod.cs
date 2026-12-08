using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The method used to create the metric. Valid values: SERVICE_LEVEL_BUILDER (created with the guided service-level experience) | METRIC_BUILDER (created with the free-form metric builder).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CreationMethod>))]
public sealed class CreationMethod : OpenStringEnum<CreationMethod>
{
    private CreationMethod(string value) : base(value)
    {
    }

    public static readonly CreationMethod ServiceLevelBuilder = new("SERVICE_LEVEL_BUILDER");

    public static readonly CreationMethod MetricBuilder = new("METRIC_BUILDER");

    public TResult Match<TResult>(Func<TResult> onServiceLevelBuilder,
        Func<TResult> onMetricBuilder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceLevelBuilder => onServiceLevelBuilder(),
            _ when this == MetricBuilder => onMetricBuilder(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceLevelBuilder, Action onMetricBuilder, Action<string> otherwise)
    {
        if (this == ServiceLevelBuilder) onServiceLevelBuilder();
        else if (this == MetricBuilder) onMetricBuilder();
        else otherwise(Value);
    }
}
