using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The message source type, that is, RAW or TEMPLATE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageSourceType>))]
public sealed class MessageSourceType : OpenStringEnum<MessageSourceType>
{
    private MessageSourceType(string value) : base(value)
    {
    }

    public static readonly MessageSourceType Template = new("TEMPLATE");

    public static readonly MessageSourceType Raw = new("RAW");

    public TResult Match<TResult>(Func<TResult> onTemplate, Func<TResult> onRaw, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Template => onTemplate(),
            _ when this == Raw => onRaw(),
            _ => otherwise(Value)
        };

    public void Match(Action onTemplate, Action onRaw, Action<string> otherwise)
    {
        if (this == Template) onTemplate();
        else if (this == Raw) onRaw();
        else otherwise(Value);
    }
}
