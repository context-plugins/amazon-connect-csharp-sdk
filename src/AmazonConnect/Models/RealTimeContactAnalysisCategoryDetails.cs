using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisCategoryDetails
{
    /// <summary>
    /// The unique identifier of the rule that created the matched category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleId")]
    public string? RuleId { get; init; }

    /// <summary>
    /// List of PointOfInterest - objects describing a single match of a rule.
    /// </summary>
    [JsonPropertyName("PointsOfInterest")]
    public required IReadOnlyList<RealTimeContactAnalysisPointOfInterest> PointsOfInterest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisCategoryDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && PointsOfInterest.ValueEquals(other.PointsOfInterest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(PointsOfInterest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
