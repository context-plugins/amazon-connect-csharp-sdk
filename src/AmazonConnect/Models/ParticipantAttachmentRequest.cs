using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ParticipantAttachmentRequest
{
    /// <summary>
    /// A unique identifier for the attachment.
    /// </summary>
    [JsonPropertyName("AttachmentId")]
    public required string AttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiration time of the URL in ISO timestamp. It's specified in ISO 8601 format: yyyy-MM-ddThh:mm:ss.SSSZ. For example, 2019-11-08T02:41:28.172Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UrlExpiryInSeconds")]
    public int? UrlExpiryInSeconds { get; init; }

    /// <summary>
    /// Specifies how a browser handles the file at the pre-signed URL. The following values are valid: INLINE Displays the file in the browser. ATTACHMENT Downloads the file. This is the default behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UrlContentDisposition")]
    public UrlContentDispositionAmazonConnectServiceParticipantApi? UrlContentDisposition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
