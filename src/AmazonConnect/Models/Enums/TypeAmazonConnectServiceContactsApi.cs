using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonConnectServiceContactsApi>))]
public sealed class TypeAmazonConnectServiceContactsApi : OpenStringEnum<TypeAmazonConnectServiceContactsApi>
{
    private TypeAmazonConnectServiceContactsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonConnectServiceContactsApi TelephoneNumber = new("TELEPHONE_NUMBER");

    public static readonly TypeAmazonConnectServiceContactsApi Voip = new("VOIP");

    public static readonly TypeAmazonConnectServiceContactsApi ContactFlow = new("CONTACT_FLOW");

    public static readonly TypeAmazonConnectServiceContactsApi ConnectPhonenumberArn = new("CONNECT_PHONENUMBER_ARN");

    public static readonly TypeAmazonConnectServiceContactsApi EmailAddress = new("EMAIL_ADDRESS");

    public TResult Match<TResult>(Func<TResult> onTelephoneNumber,
        Func<TResult> onVoip,
        Func<TResult> onContactFlow,
        Func<TResult> onConnectPhonenumberArn,
        Func<TResult> onEmailAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TelephoneNumber => onTelephoneNumber(),
            _ when this == Voip => onVoip(),
            _ when this == ContactFlow => onContactFlow(),
            _ when this == ConnectPhonenumberArn => onConnectPhonenumberArn(),
            _ when this == EmailAddress => onEmailAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onTelephoneNumber,
        Action onVoip,
        Action onContactFlow,
        Action onConnectPhonenumberArn,
        Action onEmailAddress,
        Action<string> otherwise)
    {
        if (this == TelephoneNumber) onTelephoneNumber();
        else if (this == Voip) onVoip();
        else if (this == ContactFlow) onContactFlow();
        else if (this == ConnectPhonenumberArn) onConnectPhonenumberArn();
        else if (this == EmailAddress) onEmailAddress();
        else otherwise(Value);
    }
}
