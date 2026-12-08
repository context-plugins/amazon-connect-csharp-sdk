using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<QuickConnectTypeListQuickConnects>))]
public sealed class QuickConnectTypeListQuickConnects : OpenStringEnum<QuickConnectTypeListQuickConnects>
{
    private QuickConnectTypeListQuickConnects(string value) : base(value)
    {
    }

    public static readonly QuickConnectTypeListQuickConnects User = new("USER");

    public static readonly QuickConnectTypeListQuickConnects Queue = new("QUEUE");

    public static readonly QuickConnectTypeListQuickConnects PhoneNumber = new("PHONE_NUMBER");

    public static readonly QuickConnectTypeListQuickConnects Flow = new("FLOW");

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
