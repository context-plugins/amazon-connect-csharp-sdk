using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operational state of the destination stream. The following are valid values: RUNNING: The stream is associated and healthy. Segment membership events are being published. UNHEALTHY: The stream is associated but events cannot currently be published. See FailureReason for details. STOPPED: The stream is no longer publishing segment membership events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonConnectServiceSegmentStreamsApi>))]
public sealed class StateAmazonConnectServiceSegmentStreamsApi : OpenStringEnum<StateAmazonConnectServiceSegmentStreamsApi>
{
    private StateAmazonConnectServiceSegmentStreamsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonConnectServiceSegmentStreamsApi Running = new("RUNNING");

    public static readonly StateAmazonConnectServiceSegmentStreamsApi Unhealthy = new("UNHEALTHY");

    public static readonly StateAmazonConnectServiceSegmentStreamsApi Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onUnhealthy,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onUnhealthy, Action onStopped, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
