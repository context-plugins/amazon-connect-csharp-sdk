using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operational state of destination stream for export.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonConnectServiceEventStreamsApi>))]
public sealed class StateAmazonConnectServiceEventStreamsApi : OpenStringEnum<StateAmazonConnectServiceEventStreamsApi>
{
    private StateAmazonConnectServiceEventStreamsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonConnectServiceEventStreamsApi Running = new("RUNNING");

    public static readonly StateAmazonConnectServiceEventStreamsApi Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onRunning, Func<TResult> onStopped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onStopped, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
