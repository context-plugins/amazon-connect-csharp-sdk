using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UrlContentDisposition>))]
public sealed class UrlContentDisposition : OpenStringEnum<UrlContentDisposition>
{
    private UrlContentDisposition(string value) : base(value)
    {
    }

    public static readonly UrlContentDisposition Inline = new("INLINE");

    public static readonly UrlContentDisposition Attachment = new("ATTACHMENT");

    public TResult Match<TResult>(Func<TResult> onInline,
        Func<TResult> onAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inline => onInline(),
            _ when this == Attachment => onAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onInline, Action onAttachment, Action<string> otherwise)
    {
        if (this == Inline) onInline();
        else if (this == Attachment) onAttachment();
        else otherwise(Value);
    }
}
