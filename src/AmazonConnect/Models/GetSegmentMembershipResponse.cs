using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetSegmentMembershipResponse
{
    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentDefinitionName")]
    public string? SegmentDefinitionName { get; init; }

    /// <summary>
    /// An array of maps where each contains a response per profile requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Profiles")]
    public IReadOnlyList<ProfileQueryResult>? Profiles { get; init; }

    /// <summary>
    /// An array of maps where each contains a response per profile failed for the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failures")]
    public IReadOnlyList<ProfileQueryFailures>? Failures { get; init; }

    /// <summary>
    /// The timestamp indicating when the segment membership was last computed or updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastComputedAt")]
    public DateTimeOffset? LastComputedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSegmentMembershipResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SegmentDefinitionName.ValueEquals(other.SegmentDefinitionName)
            && Profiles.ValueEquals(other.Profiles)
            && Failures.ValueEquals(other.Failures)
            && LastComputedAt.ValueEquals(other.LastComputedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SegmentDefinitionName);
        hash.AddValue(Profiles);
        hash.AddValue(Failures);
        hash.AddValue(LastComputedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
