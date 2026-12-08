using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsRecommendersRequestUpdateRecommender
{
    /// <summary>
    /// The new description to assign to the recommender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderConfig")]
    public ProfileRecommenderConfig? RecommenderConfig { get; init; }

    /// <summary>
    /// The name of a specific recommender version to activate as part of this update (for example, to roll back to a previously trained version).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderVersionName")]
    public string? RecommenderVersionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
