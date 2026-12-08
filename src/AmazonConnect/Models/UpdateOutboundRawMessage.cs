using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateOutboundRawMessage
{
    /// <summary>
    /// The email message body.
    /// </summary>
    [JsonPropertyName("Body")]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content type of the email body. Valid values: text/plain – Plain text content. text/html – HTML-formatted content.
    /// </summary>
    [JsonPropertyName("ContentType")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
