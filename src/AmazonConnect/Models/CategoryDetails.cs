using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CategoryDetails
{
    /// <summary>
    /// The section of audio where the category rule was detected.
    /// </summary>
    [JsonPropertyName("PointsOfInterest")]
    public required IReadOnlyList<PointOfInterest> PointsOfInterest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the rule that created the matched category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleId")]
    public string? RuleId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CategoryDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PointsOfInterest.ValueEquals(other.PointsOfInterest)
            && RuleId.ValueEquals(other.RuleId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PointsOfInterest);
        hash.AddValue(RuleId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
