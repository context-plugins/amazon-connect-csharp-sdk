using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContactState>))]
public sealed class ContactState : OpenStringEnum<ContactState>
{
    private ContactState(string value) : base(value)
    {
    }

    public static readonly ContactState Incoming = new("INCOMING");

    public static readonly ContactState Pending = new("PENDING");

    public static readonly ContactState Connecting = new("CONNECTING");

    public static readonly ContactState Connected = new("CONNECTED");

    public static readonly ContactState ConnectedOnhold = new("CONNECTED_ONHOLD");

    public static readonly ContactState Missed = new("MISSED");

    public static readonly ContactState Error = new("ERROR");

    public static readonly ContactState Ended = new("ENDED");

    public static readonly ContactState Rejected = new("REJECTED");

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
