using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the quick connect.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuickConnectTypeAmazonConnectServiceContactsApi>))]
public sealed class QuickConnectTypeAmazonConnectServiceContactsApi : OpenStringEnum<QuickConnectTypeAmazonConnectServiceContactsApi>
{
    private QuickConnectTypeAmazonConnectServiceContactsApi(string value) : base(value)
    {
    }

    public static readonly QuickConnectTypeAmazonConnectServiceContactsApi User = new("USER");

    public static readonly QuickConnectTypeAmazonConnectServiceContactsApi Queue = new("QUEUE");

    public static readonly QuickConnectTypeAmazonConnectServiceContactsApi PhoneNumber = new("PHONE_NUMBER");

    public static readonly QuickConnectTypeAmazonConnectServiceContactsApi Flow = new("FLOW");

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
