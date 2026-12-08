using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the metric that was retrieved. This corresponds to the metric name specified in the request, such as POSITION_IN_QUEUE or ESTIMATED_WAIT_TIME.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameContactMetricResult>))]
public sealed class NameContactMetricResult : OpenStringEnum<NameContactMetricResult>
{
    private NameContactMetricResult(string value) : base(value)
    {
    }

    public static readonly NameContactMetricResult EstimatedWaitTime = new("ESTIMATED_WAIT_TIME");

    public static readonly NameContactMetricResult PositionInQueue = new("POSITION_IN_QUEUE");

    public TResult Match<TResult>(Func<TResult> onEstimatedWaitTime,
        Func<TResult> onPositionInQueue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EstimatedWaitTime => onEstimatedWaitTime(),
            _ when this == PositionInQueue => onPositionInQueue(),
            _ => otherwise(Value)
        };

    public void Match(Action onEstimatedWaitTime, Action onPositionInQueue, Action<string> otherwise)
    {
        if (this == EstimatedWaitTime) onEstimatedWaitTime();
        else if (this == PositionInQueue) onPositionInQueue();
        else otherwise(Value);
    }
}
