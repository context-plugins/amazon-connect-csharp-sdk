using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RecommenderFilterSummary
{
    /// <summary>
    /// The name of the recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderFilterName")]
    public string? RecommenderFilterName { get; init; }

    /// <summary>
    /// The name of the recommender schema associated with this recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderSchemaName")]
    public string? RecommenderSchemaName { get; init; }

    /// <summary>
    /// The filter expression that defines which items to include or exclude from recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderFilterExpression")]
    public string? RecommenderFilterExpression { get; init; }

    /// <summary>
    /// The timestamp when the recommender filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// A description of the recommender filter's purpose and characteristics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current operational status of the recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRecommenderFilterSummary? Status { get; init; }

    /// <summary>
    /// If the recommender filter is in a failed state, provides the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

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

    public virtual bool Equals(RecommenderFilterSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderFilterName.ValueEquals(other.RecommenderFilterName)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && RecommenderFilterExpression.ValueEquals(other.RecommenderFilterExpression)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && FailureReason.ValueEquals(other.FailureReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderFilterName);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(RecommenderFilterExpression);
        hash.AddValue(CreatedAt);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(FailureReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
