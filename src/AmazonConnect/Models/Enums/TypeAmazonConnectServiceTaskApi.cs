using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates the type of field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonConnectServiceTaskApi>))]
public sealed class TypeAmazonConnectServiceTaskApi : OpenStringEnum<TypeAmazonConnectServiceTaskApi>
{
    private TypeAmazonConnectServiceTaskApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonConnectServiceTaskApi Name = new("NAME");

    public static readonly TypeAmazonConnectServiceTaskApi Description = new("DESCRIPTION");

    public static readonly TypeAmazonConnectServiceTaskApi ScheduledTime = new("SCHEDULED_TIME");

    public static readonly TypeAmazonConnectServiceTaskApi QuickConnect = new("QUICK_CONNECT");

    public static readonly TypeAmazonConnectServiceTaskApi Url = new("URL");

    public static readonly TypeAmazonConnectServiceTaskApi Number = new("NUMBER");

    public static readonly TypeAmazonConnectServiceTaskApi Text = new("TEXT");

    public static readonly TypeAmazonConnectServiceTaskApi TextArea = new("TEXT_AREA");

    public static readonly TypeAmazonConnectServiceTaskApi DateTime = new("DATE_TIME");

    public static readonly TypeAmazonConnectServiceTaskApi Boolean = new("BOOLEAN");

    public static readonly TypeAmazonConnectServiceTaskApi SingleSelect = new("SINGLE_SELECT");

    public static readonly TypeAmazonConnectServiceTaskApi Email = new("EMAIL");

    public static readonly TypeAmazonConnectServiceTaskApi SelfAssign = new("SELF_ASSIGN");

    public static readonly TypeAmazonConnectServiceTaskApi ExpiryDuration = new("EXPIRY_DURATION");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onDescription,
        Func<TResult> onScheduledTime,
        Func<TResult> onQuickConnect,
        Func<TResult> onUrl,
        Func<TResult> onNumber,
        Func<TResult> onText,
        Func<TResult> onTextArea,
        Func<TResult> onDateTime,
        Func<TResult> onBoolean,
        Func<TResult> onSingleSelect,
        Func<TResult> onEmail,
        Func<TResult> onSelfAssign,
        Func<TResult> onExpiryDuration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == Description => onDescription(),
            _ when this == ScheduledTime => onScheduledTime(),
            _ when this == QuickConnect => onQuickConnect(),
            _ when this == Url => onUrl(),
            _ when this == Number => onNumber(),
            _ when this == Text => onText(),
            _ when this == TextArea => onTextArea(),
            _ when this == DateTime => onDateTime(),
            _ when this == Boolean => onBoolean(),
            _ when this == SingleSelect => onSingleSelect(),
            _ when this == Email => onEmail(),
            _ when this == SelfAssign => onSelfAssign(),
            _ when this == ExpiryDuration => onExpiryDuration(),
            _ => otherwise(Value)
        };

    public void Match(Action onName,
        Action onDescription,
        Action onScheduledTime,
        Action onQuickConnect,
        Action onUrl,
        Action onNumber,
        Action onText,
        Action onTextArea,
        Action onDateTime,
        Action onBoolean,
        Action onSingleSelect,
        Action onEmail,
        Action onSelfAssign,
        Action onExpiryDuration,
        Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == Description) onDescription();
        else if (this == ScheduledTime) onScheduledTime();
        else if (this == QuickConnect) onQuickConnect();
        else if (this == Url) onUrl();
        else if (this == Number) onNumber();
        else if (this == Text) onText();
        else if (this == TextArea) onTextArea();
        else if (this == DateTime) onDateTime();
        else if (this == Boolean) onBoolean();
        else if (this == SingleSelect) onSingleSelect();
        else if (this == Email) onEmail();
        else if (this == SelfAssign) onSelfAssign();
        else if (this == ExpiryDuration) onExpiryDuration();
        else otherwise(Value);
    }
}
