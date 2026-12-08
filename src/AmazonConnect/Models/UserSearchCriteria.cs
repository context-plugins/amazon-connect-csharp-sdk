using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserSearchCriteria
{
    /// <summary>
    /// A list of conditions which would be applied together with an OR condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<UserSearchCriteria>? OrConditions { get; init; }

    /// <summary>
    /// A list of conditions which would be applied together with an AND condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndConditions")]
    public IReadOnlyList<UserSearchCriteria>? AndConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringCondition")]
    public StringCondition? StringCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListCondition")]
    public ListCondition? ListCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupCondition")]
    public HierarchyGroupCondition? HierarchyGroupCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserSearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndConditions.ValueEquals(other.AndConditions)
            && StringCondition.ValueEquals(other.StringCondition)
            && ListCondition.ValueEquals(other.ListCondition)
            && HierarchyGroupCondition.ValueEquals(other.HierarchyGroupCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndConditions);
        hash.AddValue(StringCondition);
        hash.AddValue(ListCondition);
        hash.AddValue(HierarchyGroupCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
