using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetRecommenderFilterResponse
{
    /// <summary>
    /// The name of the recommender filter.
    /// </summary>
    [JsonPropertyName("RecommenderFilterName")]
    public required string RecommenderFilterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filter expression that defines which items to include or exclude from recommendations.
    /// </summary>
    [JsonPropertyName("RecommenderFilterExpression")]
    public required string RecommenderFilterExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the recommender schema associated with this recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderSchemaName")]
    public string? RecommenderSchemaName { get; init; }

    /// <summary>
    /// The timestamp of when the recommender filter was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The status of the recommender filter.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceRecommenderFiltersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// If the recommender filter failed, provides the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRecommenderFilterResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderFilterName.ValueEquals(other.RecommenderFilterName)
            && RecommenderFilterExpression.ValueEquals(other.RecommenderFilterExpression)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && FailureReason.ValueEquals(other.FailureReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderFilterName);
        hash.AddValue(RecommenderFilterExpression);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(FailureReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
