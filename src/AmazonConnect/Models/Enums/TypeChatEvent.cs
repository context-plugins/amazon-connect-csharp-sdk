using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of chat integration event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeChatEvent>))]
public sealed class TypeChatEvent : OpenStringEnum<TypeChatEvent>
{
    private TypeChatEvent(string value) : base(value)
    {
    }

    public static readonly TypeChatEvent Disconnect = new("DISCONNECT");

    public static readonly TypeChatEvent Message = new("MESSAGE");

    public static readonly TypeChatEvent Event = new("EVENT");

    public TResult Match<TResult>(Func<TResult> onDisconnect,
        Func<TResult> onMessage,
        Func<TResult> onEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disconnect => onDisconnect(),
            _ when this == Message => onMessage(),
            _ when this == Event => onEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisconnect, Action onMessage, Action onEvent, Action<string> otherwise)
    {
        if (this == Disconnect) onDisconnect();
        else if (this == Message) onMessage();
        else if (this == Event) onEvent();
        else otherwise(Value);
    }
}
