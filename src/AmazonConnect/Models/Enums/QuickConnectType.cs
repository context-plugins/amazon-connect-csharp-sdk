using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of quick connect. In the Connect Customer admin website, when you create a quick connect, you are prompted to assign one of the following types: Agent (USER), External (PHONE_NUMBER), or Queue (QUEUE).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuickConnectType>))]
public sealed class QuickConnectType : OpenStringEnum<QuickConnectType>
{
    private QuickConnectType(string value) : base(value)
    {
    }

    public static readonly QuickConnectType User = new("USER");

    public static readonly QuickConnectType Queue = new("QUEUE");

    public static readonly QuickConnectType PhoneNumber = new("PHONE_NUMBER");

    public static readonly QuickConnectType Flow = new("FLOW");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onQueue,
        Func<TResult> onPhoneNumber,
        Func<TResult> onFlow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Queue => onQueue(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == Flow => onFlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onQueue, Action onPhoneNumber, Action onFlow, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Queue) onQueue();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == Flow) onFlow();
        else otherwise(Value);
    }
}
