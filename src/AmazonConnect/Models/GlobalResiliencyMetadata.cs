using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GlobalResiliencyMetadata
{
    /// <summary>
    /// The current AWS region in which the contact is active. This indicates where the contact is being processed in real-time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveRegion")]
    public string? ActiveRegion { get; init; }

    /// <summary>
    /// The AWS region where the contact was originally created and initiated. This may differ from the ActiveRegion if the contact has been transferred across regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginRegion")]
    public string? OriginRegion { get; init; }

    /// <summary>
    /// The identifier of the traffic distribution group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDistributionGroupId")]
    public string? TrafficDistributionGroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
