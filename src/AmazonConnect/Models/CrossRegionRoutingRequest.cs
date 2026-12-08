using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CrossRegionRoutingRequest
{
    /// <summary>
    /// Set to true to disable cross-region routing for all Regions associated with this instance. Set to false to re-enable cross-region routing.
    /// </summary>
    [JsonPropertyName("IsolatedAll")]
    public required bool IsolatedAll { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
