using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateOutboundEmailContent
{
    /// <summary>
    /// The message source type. The only supported value is RAW.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("MessageSourceType")]
    public string MessageSourceType { get; private init; } = "RAW";

    [JsonPropertyName("RawMessage")]
    public required UpdateOutboundRawMessage RawMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
