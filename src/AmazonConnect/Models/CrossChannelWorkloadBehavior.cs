using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record CrossChannelWorkloadBehavior
{
    /// <summary>
    /// Specifies the routing behavior for an agent handling their current channel and workload type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelWorkloadBehaviorType")]
    public ChannelWorkloadBehaviorType? ChannelWorkloadBehaviorType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
