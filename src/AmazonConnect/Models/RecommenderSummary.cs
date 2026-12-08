using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RecommenderSummary
{
    /// <summary>
    /// The name of the recommender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderName")]
    public string? RecommenderName { get; init; }

    /// <summary>
    /// The name of the recipe used by this recommender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeName")]
    public RecipeName? RecipeName { get; init; }

    /// <summary>
    /// The name of the recommender schema associated with this recommender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderSchemaName")]
    public string? RecommenderSchemaName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderConfig")]
    public ProfileRecommenderConfig? RecommenderConfig { get; init; }

    /// <summary>
    /// The timestamp when the recommender was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// A description of the recommender's purpose and characteristics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current operational status of the recommender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRecommenderSummary? Status { get; init; }

    /// <summary>
    /// The timestamp of when the recommender was edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If the recommender is in a failed state, provides the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRecommenderUpdate")]
    public RecommenderUpdate? LatestRecommenderUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommenderSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderName.ValueEquals(other.RecommenderName)
            && RecipeName.ValueEquals(other.RecipeName)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && RecommenderConfig.ValueEquals(other.RecommenderConfig)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && FailureReason.ValueEquals(other.FailureReason)
            && LatestRecommenderUpdate.ValueEquals(other.LatestRecommenderUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderName);
        hash.AddValue(RecipeName);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(RecommenderConfig);
        hash.AddValue(CreatedAt);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(FailureReason);
        hash.AddValue(LatestRecommenderUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
