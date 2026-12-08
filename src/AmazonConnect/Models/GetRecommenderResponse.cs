using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetRecommenderResponse
{
    /// <summary>
    /// The name of the recommender.
    /// </summary>
    [JsonPropertyName("RecommenderName")]
    public required string RecommenderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the recipe used by the recommender to generate recommendations.
    /// </summary>
    [JsonPropertyName("RecommenderRecipeName")]
    public required RecommenderRecipeName RecommenderRecipeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// A detailed description of the recommender providing information about its purpose and functionality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the recommender, indicating whether it is active, creating, updating, or in another state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceRecommendersApi? Status { get; init; }

    /// <summary>
    /// The timestamp of when the recommender was edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the recommender was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// If the recommender fails, provides the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRecommenderUpdate")]
    public RecommenderUpdate? LatestRecommenderUpdate { get; init; }

    /// <summary>
    /// The name of the recommender version currently serving recommendations. Omitted when no active recommender version is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveRecommenderVersionName")]
    public string? ActiveRecommenderVersionName { get; init; }

    /// <summary>
    /// A set of metrics that provide information about the recommender's training performance and accuracy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrainingMetrics")]
    public IReadOnlyList<TrainingMetrics>? TrainingMetrics { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRecommenderResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderName.ValueEquals(other.RecommenderName)
            && RecommenderRecipeName.ValueEquals(other.RecommenderRecipeName)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && RecommenderConfig.ValueEquals(other.RecommenderConfig)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && FailureReason.ValueEquals(other.FailureReason)
            && LatestRecommenderUpdate.ValueEquals(other.LatestRecommenderUpdate)
            && ActiveRecommenderVersionName.ValueEquals(other.ActiveRecommenderVersionName)
            && TrainingMetrics.ValueEquals(other.TrainingMetrics)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderName);
        hash.AddValue(RecommenderRecipeName);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(RecommenderConfig);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(FailureReason);
        hash.AddValue(LatestRecommenderUpdate);
        hash.AddValue(ActiveRecommenderVersionName);
        hash.AddValue(TrainingMetrics);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
