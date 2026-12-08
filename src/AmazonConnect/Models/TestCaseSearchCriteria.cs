using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TestCaseSearchCriteria
{
    /// <summary>
    /// A list of conditions which would be applied together with an OR condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<TestCaseSearchCriteria>? OrConditions { get; init; }

    /// <summary>
    /// A list of conditions which would be applied together with an AND condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndConditions")]
    public IReadOnlyList<TestCaseSearchCriteria>? AndConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringCondition")]
    public StringCondition? StringCondition { get; init; }

    /// <summary>
    /// The status of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCondition")]
    public StatusConditionTestCaseSearchCriteria? StatusCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestCaseSearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndConditions.ValueEquals(other.AndConditions)
            && StringCondition.ValueEquals(other.StringCondition)
            && StatusCondition.ValueEquals(other.StatusCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndConditions);
        hash.AddValue(StringCondition);
        hash.AddValue(StatusCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
