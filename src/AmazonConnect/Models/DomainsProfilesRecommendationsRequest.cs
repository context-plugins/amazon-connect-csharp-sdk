using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsProfilesRecommendationsRequest
{
    /// <summary>
    /// The unique name of the recommender.
    /// </summary>
    [JsonPropertyName("RecommenderName")]
    public required string RecommenderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contextual metadata used to provide dynamic runtime information to tailor recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public IReadOnlyDictionary<string, string>? Context
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of filters to apply to the returned recommendations. Filters define criteria for including or excluding items from the recommendation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderFilters")]
    public IReadOnlyList<RecommenderFilter>? RecommenderFilters { get; init; }

    /// <summary>
    /// A list of promotional filters to apply to the recommendations. Promotional filters allow you to promote specific items within a configurable subset of recommendation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderPromotionalFilters")]
    public IReadOnlyList<RecommenderPromotionalFilter>? RecommenderPromotionalFilters { get; init; }

    /// <summary>
    /// A list of item IDs to rank for the user. Use this when you want to re-rank a specific set of items rather than getting recommendations from the full item catalog. Required for personalized-ranking use cases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CandidateIds")]
    public IReadOnlyList<string>? CandidateIds { get; init; }

    /// <summary>
    /// The maximum number of recommendations to return. The default value is 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataConfig")]
    public MetadataConfig? MetadataConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiversityConfig")]
    public RecommendationDiversityConfig? DiversityConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsProfilesRecommendationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderName.ValueEquals(other.RecommenderName)
            && Context.ValueEquals(other.Context)
            && RecommenderFilters.ValueEquals(other.RecommenderFilters)
            && RecommenderPromotionalFilters.ValueEquals(other.RecommenderPromotionalFilters)
            && CandidateIds.ValueEquals(other.CandidateIds)
            && MaxResults.ValueEquals(other.MaxResults)
            && MetadataConfig.ValueEquals(other.MetadataConfig)
            && DiversityConfig.ValueEquals(other.DiversityConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderName);
        hash.AddValue(Context);
        hash.AddValue(RecommenderFilters);
        hash.AddValue(RecommenderPromotionalFilters);
        hash.AddValue(CandidateIds);
        hash.AddValue(MaxResults);
        hash.AddValue(MetadataConfig);
        hash.AddValue(DiversityConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
