using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RelatedItemsConfiguration
{
    /// <summary>
    /// Whether to move Comment related items to the primary case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public bool? Comment { get; init; }

    /// <summary>
    /// Whether to move Case related items to the primary case. If the primary case already links to the same case, the secondary case's link is removed instead of moved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectCase")]
    public bool? ConnectCase { get; init; }

    /// <summary>
    /// Whether to move Contact related items to the primary case. If the same contact is related to both cases, the primary case keeps its related item and gets any tag keys that only the secondary case's related item has.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public bool? Contact { get; init; }

    /// <summary>
    /// Whether to move Custom related items to the primary case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom")]
    public bool? Custom { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
