using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specifies how a browser handles the file at the pre-signed URL. The following values are valid: INLINE Displays the file in the browser. ATTACHMENT Downloads the file. This is the default behavior.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UrlContentDispositionAmazonConnectServiceParticipantApi>))]
public sealed class UrlContentDispositionAmazonConnectServiceParticipantApi : OpenStringEnum<UrlContentDispositionAmazonConnectServiceParticipantApi>
{
    private UrlContentDispositionAmazonConnectServiceParticipantApi(string value) : base(value)
    {
    }

    public static readonly UrlContentDispositionAmazonConnectServiceParticipantApi Inline = new("INLINE");

    public static readonly UrlContentDispositionAmazonConnectServiceParticipantApi Attachment = new("ATTACHMENT");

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
