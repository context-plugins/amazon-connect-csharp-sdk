using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the transition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonConnectServiceContactsApi>))]
public sealed class StateAmazonConnectServiceContactsApi : OpenStringEnum<StateAmazonConnectServiceContactsApi>
{
    private StateAmazonConnectServiceContactsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonConnectServiceContactsApi Initial = new("INITIAL");

    public static readonly StateAmazonConnectServiceContactsApi Connected = new("CONNECTED");

    public static readonly StateAmazonConnectServiceContactsApi Disconnected = new("DISCONNECTED");

    public static readonly StateAmazonConnectServiceContactsApi Missed = new("MISSED");

    public TResult Match<TResult>(Func<TResult> onInitial,
        Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<TResult> onMissed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initial => onInitial(),
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ when this == Missed => onMissed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitial,
        Action onConnected,
        Action onDisconnected,
        Action onMissed,
        Action<string> otherwise)
    {
        if (this == Initial) onInitial();
        else if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else if (this == Missed) onMissed();
        else otherwise(Value);
    }
}
