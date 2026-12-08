using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the metric to retrieve. Supported values are POSITION_IN_QUEUE (returns the contact's current position in the queue) and ESTIMATED_WAIT_TIME (returns the predicted wait time in seconds).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name EstimatedWaitTime = new("ESTIMATED_WAIT_TIME");

    public static readonly Name PositionInQueue = new("POSITION_IN_QUEUE");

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
