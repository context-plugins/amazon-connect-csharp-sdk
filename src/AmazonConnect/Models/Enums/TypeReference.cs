using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the reference. DATE must be of type Epoch timestamp.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeReference>))]
public sealed class TypeReference : OpenStringEnum<TypeReference>
{
    private TypeReference(string value) : base(value)
    {
    }

    public static readonly TypeReference Url = new("URL");

    public static readonly TypeReference Attachment = new("ATTACHMENT");

    public static readonly TypeReference ContactAnalysis = new("CONTACT_ANALYSIS");

    public static readonly TypeReference Number = new("NUMBER");

    public static readonly TypeReference String = new("STRING");

    public static readonly TypeReference Date = new("DATE");

    public static readonly TypeReference Email = new("EMAIL");

    public static readonly TypeReference EmailMessage = new("EMAIL_MESSAGE");

    public static readonly TypeReference EmailMessagePlainText = new("EMAIL_MESSAGE_PLAIN_TEXT");

    public static readonly TypeReference EmailMessagePlainTextRedacted = new("EMAIL_MESSAGE_PLAIN_TEXT_REDACTED");

    public static readonly TypeReference EmailMessageRedacted = new("EMAIL_MESSAGE_REDACTED");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onAttachment,
        Func<TResult> onContactAnalysis,
        Func<TResult> onNumber,
        Func<TResult> onString,
        Func<TResult> onDate,
        Func<TResult> onEmail,
        Func<TResult> onEmailMessage,
        Func<TResult> onEmailMessagePlainText,
        Func<TResult> onEmailMessagePlainTextRedacted,
        Func<TResult> onEmailMessageRedacted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == Attachment => onAttachment(),
            _ when this == ContactAnalysis => onContactAnalysis(),
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ when this == Date => onDate(),
            _ when this == Email => onEmail(),
            _ when this == EmailMessage => onEmailMessage(),
            _ when this == EmailMessagePlainText => onEmailMessagePlainText(),
            _ when this == EmailMessagePlainTextRedacted => onEmailMessagePlainTextRedacted(),
            _ when this == EmailMessageRedacted => onEmailMessageRedacted(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl,
        Action onAttachment,
        Action onContactAnalysis,
        Action onNumber,
        Action onString,
        Action onDate,
        Action onEmail,
        Action onEmailMessage,
        Action onEmailMessagePlainText,
        Action onEmailMessagePlainTextRedacted,
        Action onEmailMessageRedacted,
        Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == Attachment) onAttachment();
        else if (this == ContactAnalysis) onContactAnalysis();
        else if (this == Number) onNumber();
        else if (this == String) onString();
        else if (this == Date) onDate();
        else if (this == Email) onEmail();
        else if (this == EmailMessage) onEmailMessage();
        else if (this == EmailMessagePlainText) onEmailMessagePlainText();
        else if (this == EmailMessagePlainTextRedacted) onEmailMessagePlainTextRedacted();
        else if (this == EmailMessageRedacted) onEmailMessageRedacted();
        else otherwise(Value);
    }
}
