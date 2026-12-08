using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsRecommenderFiltersRequest
{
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
    /// The name of the recommender schema to use for this recommender filter. If not specified, the default schema is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecommenderSchemaName")]
    public string? RecommenderSchemaName { get; init; }

    /// <summary>
    /// A description of the recommender filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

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

    public virtual bool Equals(DomainsRecommenderFiltersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommenderFilterExpression.ValueEquals(other.RecommenderFilterExpression)
            && RecommenderSchemaName.ValueEquals(other.RecommenderSchemaName)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommenderFilterExpression);
        hash.AddValue(RecommenderSchemaName);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
