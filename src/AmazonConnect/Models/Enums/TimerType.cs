using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of timer. IDLE indicates the timer applies for considering a human chat participant as idle. DISCONNECT_NONCUSTOMER indicates the timer applies to automatically disconnecting a chat participant due to idleness.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimerType>))]
public sealed class TimerType : OpenStringEnum<TimerType>
{
    private TimerType(string value) : base(value)
    {
    }

    public static readonly TimerType Idle = new("IDLE");

    public static readonly TimerType DisconnectNoncustomer = new("DISCONNECT_NONCUSTOMER");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onDisconnectNoncustomer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == DisconnectNoncustomer => onDisconnectNoncustomer(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle, Action onDisconnectNoncustomer, Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == DisconnectNoncustomer) onDisconnectNoncustomer();
        else otherwise(Value);
    }
}
