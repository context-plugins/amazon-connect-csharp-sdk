using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MatchItem
{
    /// <summary>
    /// The unique identifiers for this group of profiles that match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchId")]
    public string? MatchId { get; init; }

    /// <summary>
    /// A list of identifiers for profiles that match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileIds")]
    public IReadOnlyList<string>? ProfileIds { get; init; }

    /// <summary>
    /// A number between 0 and 1, where a higher score means higher similarity. Examining match confidence scores lets you distinguish between groups of similar records in which the system is highly confident (which you may decide to merge), groups of similar records about which the system is uncertain (which you may decide to have reviewed by a human), and groups of similar records that the system deems to be unlikely (which you may decide to reject). Given confidence scores vary as per the data input, it should not be used an absolute measure of matching quality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfidenceScore")]
    public double? ConfidenceScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchId.ValueEquals(other.MatchId)
            && ProfileIds.ValueEquals(other.ProfileIds)
            && ConfidenceScore.ValueEquals(other.ConfidenceScore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchId);
        hash.AddValue(ProfileIds);
        hash.AddValue(ConfidenceScore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
