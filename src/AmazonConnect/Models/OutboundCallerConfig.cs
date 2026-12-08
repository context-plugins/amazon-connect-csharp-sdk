using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record OutboundCallerConfig
{
    /// <summary>
    /// The caller ID name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundCallerIdName")]
    public string? OutboundCallerIdName { get; init; }

    /// <summary>
    /// The caller ID number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundCallerIdNumberId")]
    public string? OutboundCallerIdNumberId { get; init; }

    /// <summary>
    /// The outbound whisper flow to be used during an outbound call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundFlowId")]
    public string? OutboundFlowId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
