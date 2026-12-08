using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record OutboundStrategy
{
    /// <summary>
    /// Type of the outbound strategy.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "AGENT_FIRST";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Config")]
    public OutboundStrategyConfig? Config { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
