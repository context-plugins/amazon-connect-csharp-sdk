using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SearchContactsAdditionalTimeRange
{
    /// <summary>
    /// List of criteria of the time range to additionally filter on.
    /// </summary>
    [JsonPropertyName("Criteria")]
    public required IReadOnlyList<SearchContactsAdditionalTimeRangeCriteria> Criteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match type combining multiple time range filters.
    /// </summary>
    [JsonPropertyName("MatchType")]
    public required MatchTypeSearchContactsAdditionalTimeRange MatchType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchContactsAdditionalTimeRange? other)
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
