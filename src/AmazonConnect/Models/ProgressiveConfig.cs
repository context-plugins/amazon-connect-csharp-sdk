using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ProgressiveConfig
{
    [JsonPropertyName("bandwidthAllocation")]
    public required double BandwidthAllocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
