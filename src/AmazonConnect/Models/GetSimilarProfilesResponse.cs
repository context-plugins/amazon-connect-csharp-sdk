using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetSimilarProfilesResponse
{
    /// <summary>
    /// Set of profileIds that belong to the same matching group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileIds")]
    public IReadOnlyList<string>? ProfileIds { get; init; }

    /// <summary>
    /// The string matchId that the similar profiles belong to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchId")]
    public string? MatchId { get; init; }

    /// <summary>
    /// Specify the type of matching to get similar profiles for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchType")]
    public MatchTypeAmazonConnectServiceOperationsApi? MatchType { get; init; }

    /// <summary>
    /// The integer rule level that the profiles matched on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleLevel")]
    public int? RuleLevel { get; init; }

    /// <summary>
    /// It only has value when the MatchType is ML_BASED_MATCHING.A number between 0 and 1, where a higher score means higher similarity. Examining match confidence scores lets you distinguish between groups of similar records in which the system is highly confident (which you may decide to merge), groups of similar records about which the system is uncertain (which you may decide to have reviewed by a human), and groups of similar records that the system deems to be unlikely (which you may decide to reject). Given confidence scores vary as per the data input, it should not be used as an absolute meas
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfidenceScore")]
    public double? ConfidenceScore { get; init; }

    /// <summary>
    /// The pagination token from the previous GetSimilarProfiles API call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSimilarProfilesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileIds.ValueEquals(other.ProfileIds)
            && MatchId.ValueEquals(other.MatchId)
            && MatchType.ValueEquals(other.MatchType)
            && RuleLevel.ValueEquals(other.RuleLevel)
            && ConfidenceScore.ValueEquals(other.ConfidenceScore)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileIds);
        hash.AddValue(MatchId);
        hash.AddValue(MatchType);
        hash.AddValue(RuleLevel);
        hash.AddValue(ConfidenceScore);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
