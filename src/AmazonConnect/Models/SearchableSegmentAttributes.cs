using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SearchableSegmentAttributes
{
    /// <summary>
    /// The list of criteria based on searchable segment attributes.
    /// </summary>
    [JsonPropertyName("Criteria")]
    public required IReadOnlyList<SearchableSegmentAttributesCriteria> Criteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match type combining search criteria using multiple searchable segment attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchType")]
    public MatchTypeSearchableSegmentAttributes? MatchType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchableSegmentAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Criteria.ValueEquals(other.Criteria)
            && MatchType.ValueEquals(other.MatchType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Criteria);
        hash.AddValue(MatchType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
