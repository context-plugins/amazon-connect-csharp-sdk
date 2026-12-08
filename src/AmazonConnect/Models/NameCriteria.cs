using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record NameCriteria
{
    /// <summary>
    /// The words or phrases used to match the contact name.
    /// </summary>
    [JsonPropertyName("SearchText")]
    public required IReadOnlyList<string> SearchText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match type combining name search criteria using multiple search texts in a name criteria.
    /// </summary>
    [JsonPropertyName("MatchType")]
    public required MatchTypeNameCriteria MatchType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NameCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SearchText.ValueEquals(other.SearchText)
            && MatchType.ValueEquals(other.MatchType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SearchText);
        hash.AddValue(MatchType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
