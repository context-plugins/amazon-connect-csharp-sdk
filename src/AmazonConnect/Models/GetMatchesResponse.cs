using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetMatchesResponse
{
    /// <summary>
    /// If there are additional results, this is the token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The timestamp this version of Match Result generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchGenerationDate")]
    public DateTimeOffset? MatchGenerationDate { get; init; }

    /// <summary>
    /// The number of potential matches found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PotentialMatches")]
    public int? PotentialMatches { get; init; }

    /// <summary>
    /// The list of matched profiles for this instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Matches")]
    public IReadOnlyList<MatchItem>? Matches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMatchesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && MatchGenerationDate.ValueEquals(other.MatchGenerationDate)
            && PotentialMatches.ValueEquals(other.PotentialMatches)
            && Matches.ValueEquals(other.Matches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(MatchGenerationDate);
        hash.AddValue(PotentialMatches);
        hash.AddValue(Matches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
