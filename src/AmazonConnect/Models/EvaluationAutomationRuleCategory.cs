using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationAutomationRuleCategory
{
    /// <summary>
    /// A category label.
    /// </summary>
    [JsonPropertyName("Category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An automation condition for a Contact Lens category.
    /// </summary>
    [JsonPropertyName("Condition")]
    public required Condition Condition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A point of interest in a contact transcript that indicates match of condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsOfInterest")]
    public IReadOnlyList<EvaluationTranscriptPointOfInterest>? PointsOfInterest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationAutomationRuleCategory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && Condition.ValueEquals(other.Condition)
            && PointsOfInterest.ValueEquals(other.PointsOfInterest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(Condition);
        hash.AddValue(PointsOfInterest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
