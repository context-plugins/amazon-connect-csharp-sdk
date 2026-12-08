using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the contact. When AgentContactState is set to CONNECTED_ONHOLD, StateStartTimestamp is not changed. Instead, StateStartTimestamp reflects the time the contact was CONNECTED to the agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentContactState>))]
public sealed class AgentContactState : OpenStringEnum<AgentContactState>
{
    private AgentContactState(string value) : base(value)
    {
    }

    public static readonly AgentContactState Incoming = new("INCOMING");

    public static readonly AgentContactState Pending = new("PENDING");

    public static readonly AgentContactState Connecting = new("CONNECTING");

    public static readonly AgentContactState Connected = new("CONNECTED");

    public static readonly AgentContactState ConnectedOnhold = new("CONNECTED_ONHOLD");

    public static readonly AgentContactState Missed = new("MISSED");

    public static readonly AgentContactState Error = new("ERROR");

    public static readonly AgentContactState Ended = new("ENDED");

    public static readonly AgentContactState Rejected = new("REJECTED");

    public TResult Match<TResult>(Func<TResult> onIncoming,
        Func<TResult> onPending,
        Func<TResult> onConnecting,
        Func<TResult> onConnected,
        Func<TResult> onConnectedOnhold,
        Func<TResult> onMissed,
        Func<TResult> onError,
        Func<TResult> onEnded,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Incoming => onIncoming(),
            _ when this == Pending => onPending(),
            _ when this == Connecting => onConnecting(),
            _ when this == Connected => onConnected(),
            _ when this == ConnectedOnhold => onConnectedOnhold(),
            _ when this == Missed => onMissed(),
            _ when this == Error => onError(),
            _ when this == Ended => onEnded(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncoming,
        Action onPending,
        Action onConnecting,
        Action onConnected,
        Action onConnectedOnhold,
        Action onMissed,
        Action onError,
        Action onEnded,
        Action onRejected,
        Action<string> otherwise)
    {
        if (this == Incoming) onIncoming();
        else if (this == Pending) onPending();
        else if (this == Connecting) onConnecting();
        else if (this == Connected) onConnected();
        else if (this == ConnectedOnhold) onConnectedOnhold();
        else if (this == Missed) onMissed();
        else if (this == Error) onError();
        else if (this == Ended) onEnded();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
