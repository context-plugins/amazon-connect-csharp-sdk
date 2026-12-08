using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationSearchCriteria
{
    /// <summary>
    /// A list of conditions which would be applied together with an OR condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<EvaluationSearchCriteria>? OrConditions { get; init; }

    /// <summary>
    /// A list of conditions which would be applied together with an AND condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndConditions")]
    public IReadOnlyList<EvaluationSearchCriteria>? AndConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringCondition")]
    public StringCondition? StringCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberCondition")]
    public NumberCondition? NumberCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BooleanCondition")]
    public BooleanCondition? BooleanCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeCondition")]
    public DateTimeCondition? DateTimeCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecimalCondition")]
    public DecimalCondition? DecimalCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationSearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndConditions.ValueEquals(other.AndConditions)
            && StringCondition.ValueEquals(other.StringCondition)
            && NumberCondition.ValueEquals(other.NumberCondition)
            && BooleanCondition.ValueEquals(other.BooleanCondition)
            && DateTimeCondition.ValueEquals(other.DateTimeCondition)
            && DecimalCondition.ValueEquals(other.DecimalCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndConditions);
        hash.AddValue(StringCondition);
        hash.AddValue(NumberCondition);
        hash.AddValue(BooleanCondition);
        hash.AddValue(DateTimeCondition);
        hash.AddValue(DecimalCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
