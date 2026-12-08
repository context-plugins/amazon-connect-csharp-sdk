using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record OutboundEmailContent
{
    /// <summary>
    /// The message source type, that is, RAW or TEMPLATE.
    /// </summary>
    [JsonPropertyName("MessageSourceType")]
    public required MessageSourceType MessageSourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplatedMessageConfig")]
    public TemplatedMessageConfig? TemplatedMessageConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RawMessage")]
    public OutboundRawMessage? RawMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
