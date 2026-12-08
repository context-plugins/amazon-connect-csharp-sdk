using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The subscription status of the segment. The following are valid values: STARTING: The segment is being prepared to publish membership events. RUNNING: The segment is actively publishing membership events to the stream. STOPPED: The segment has stopped publishing membership events. FAILED: The segment failed to publish membership events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceSegmentStreamsApi>))]
public sealed class StatusAmazonConnectServiceSegmentStreamsApi : OpenStringEnum<StatusAmazonConnectServiceSegmentStreamsApi>
{
    private StatusAmazonConnectServiceSegmentStreamsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceSegmentStreamsApi Starting = new("STARTING");

    public static readonly StatusAmazonConnectServiceSegmentStreamsApi Running = new("RUNNING");

    public static readonly StatusAmazonConnectServiceSegmentStreamsApi Stopped = new("STOPPED");

    public static readonly StatusAmazonConnectServiceSegmentStreamsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onStopped,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Stopped => onStopped(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting, Action onRunning, Action onStopped, Action onFailed, Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Stopped) onStopped();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
