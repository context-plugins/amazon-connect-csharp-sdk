using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsRecommendationsRequest
{
    /// <summary>
    /// A searchable identifier of a customer profile. You can use a predefined key, such as _profileId, _phone, or _email, or a custom-defined key.
    /// </summary>
    [JsonPropertyName("KeyName")]
    public required string KeyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key values. Provide one value for each field of the search key.
    /// </summary>
    [JsonPropertyName("KeyValues")]
    public required IReadOnlyList<string> KeyValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Recommender")]
    public required Recommender Recommender
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of item IDs to rank for the user. Use this when you want to re-rank a specific set of items rather than getting recommendations from the full item catalog. Required for personalized-ranking use cases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CandidateIds")]
    public IReadOnlyList<string>? CandidateIds { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Diversity")]
    public RecommendationDiversityConfig? Diversity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public RecommendationMetadata? Metadata { get; init; }

    /// <summary>
    /// The maximum number of recommendations to return. The default value is 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecommendations")]
    public int? MaxRecommendations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsRecommendationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyName.ValueEquals(other.KeyName)
            && KeyValues.ValueEquals(other.KeyValues)
            && Recommender.ValueEquals(other.Recommender)
            && CandidateIds.ValueEquals(other.CandidateIds)
            && Context.ValueEquals(other.Context)
            && Diversity.ValueEquals(other.Diversity)
            && Metadata.ValueEquals(other.Metadata)
            && MaxRecommendations.ValueEquals(other.MaxRecommendations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyName);
        hash.AddValue(KeyValues);
        hash.AddValue(Recommender);
        hash.AddValue(CandidateIds);
        hash.AddValue(Context);
        hash.AddValue(Diversity);
        hash.AddValue(Metadata);
        hash.AddValue(MaxRecommendations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
