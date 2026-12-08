using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current lifecycle status of the subscription. The following are valid values: STARTING: Initial snapshot is in progress. RUNNING: Notifications are active and running. STOPPED: Notifications have been stopped. FAILED: Notifications failed (for example, the Amazon Kinesis data stream became inaccessible).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceSubscriptionsApi>))]
public sealed class StatusAmazonConnectServiceSubscriptionsApi : OpenStringEnum<StatusAmazonConnectServiceSubscriptionsApi>
{
    private StatusAmazonConnectServiceSubscriptionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceSubscriptionsApi Starting = new("STARTING");

    public static readonly StatusAmazonConnectServiceSubscriptionsApi Running = new("RUNNING");

    public static readonly StatusAmazonConnectServiceSubscriptionsApi Stopped = new("STOPPED");

    public static readonly StatusAmazonConnectServiceSubscriptionsApi Failed = new("FAILED");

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
