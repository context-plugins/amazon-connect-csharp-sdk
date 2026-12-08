using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MetricSearchCriteria
{
    /// <summary>
    /// A list of conditions to be met, where at least one condition must be satisfied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<MetricSearchCriteria>? OrConditions { get; init; }

    /// <summary>
    /// A list of conditions that must all be satisfied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndConditions")]
    public IReadOnlyList<MetricSearchCriteria>? AndConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringCondition")]
    public StringCondition? StringCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BooleanCondition")]
    public BooleanCondition? BooleanCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricSearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndConditions.ValueEquals(other.AndConditions)
            && StringCondition.ValueEquals(other.StringCondition)
            && BooleanCondition.ValueEquals(other.BooleanCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndConditions);
        hash.AddValue(StringCondition);
        hash.AddValue(BooleanCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
