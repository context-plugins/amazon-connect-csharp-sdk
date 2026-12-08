using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Categories
{
    /// <summary>
    /// The category rules that have been matched in the analyzed segment.
    /// </summary>
    [JsonPropertyName("MatchedCategories")]
    public required IReadOnlyList<string> MatchedCategories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The category rule that was matched and when it occurred in the transcript.
    /// </summary>
    [JsonPropertyName("MatchedDetails")]
    public required IReadOnlyDictionary<string, CategoryDetails> MatchedDetails
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Categories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchedCategories.ValueEquals(other.MatchedCategories)
            && MatchedDetails.ValueEquals(other.MatchedDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchedCategories);
        hash.AddValue(MatchedDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
