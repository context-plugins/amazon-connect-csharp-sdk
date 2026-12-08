using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The content type of the field. Used for determining equality when searching.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentTypeAmazonConnectServiceObjectTypesApi>))]
public sealed class ContentTypeAmazonConnectServiceObjectTypesApi : OpenStringEnum<ContentTypeAmazonConnectServiceObjectTypesApi>
{
    private ContentTypeAmazonConnectServiceObjectTypesApi(string value) : base(value)
    {
    }

    public static readonly ContentTypeAmazonConnectServiceObjectTypesApi String = new("STRING");

    public static readonly ContentTypeAmazonConnectServiceObjectTypesApi Number = new("NUMBER");

    public static readonly ContentTypeAmazonConnectServiceObjectTypesApi PhoneNumber = new("PHONE_NUMBER");

    public static readonly ContentTypeAmazonConnectServiceObjectTypesApi EmailAddress = new("EMAIL_ADDRESS");

    public static readonly ContentTypeAmazonConnectServiceObjectTypesApi Name = new("NAME");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onPhoneNumber,
        Func<TResult> onEmailAddress,
        Func<TResult> onName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == EmailAddress => onEmailAddress(),
            _ when this == Name => onName(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onNumber,
        Action onPhoneNumber,
        Action onEmailAddress,
        Action onName,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == EmailAddress) onEmailAddress();
        else if (this == Name) onName();
        else otherwise(Value);
    }
}
