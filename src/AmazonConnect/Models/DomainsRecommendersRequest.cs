using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainsRecommendersRequest
{
    /// <summary>
    /// The name of the recommeder recipe.
    /// </summary>
    [JsonPropertyName("RecommenderRecipeName")]
    public required RecommenderRecipeNameDomainsRecommendersRequest RecommenderRecipeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderConfig")]
    public ProfileRecommenderConfig? RecommenderConfig { get; init; }

    /// <summary>
    /// The description of the domain object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the recommender schema to use for this recommender. If not specified, the default schema is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderSchemaName")]
    public string? RecommenderSchemaName { get; init; }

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

    public virtual bool Equals(DomainsRecommendersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderRecipeName.ValueEquals(other.RecommenderRecipeName)
            && RecommenderConfig.ValueEquals(other.RecommenderConfig)
            && Description.ValueEquals(other.Description)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderRecipeName);
        hash.AddValue(RecommenderConfig);
        hash.AddValue(Description);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
