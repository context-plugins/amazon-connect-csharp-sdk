using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record InboundEmailContent
{
    /// <summary>
    /// The message source type, that is, RAW.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("MessageSourceType")]
    public string MessageSourceType { get; private init; } = "RAW";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RawMessage")]
    public InboundRawMessage? RawMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
