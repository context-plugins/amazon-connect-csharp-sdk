using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ControlPlaneUserAttributeFilter
{
    /// <summary>
    /// A list of conditions which would be applied together with an OR condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrConditions")]
    public IReadOnlyList<AttributeAndCondition>? OrConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndCondition")]
    public AttributeAndCondition? AndCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagCondition")]
    public TagCondition? TagCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupCondition")]
    public HierarchyGroupCondition? HierarchyGroupCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ControlPlaneUserAttributeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrConditions.ValueEquals(other.OrConditions)
            && AndCondition.ValueEquals(other.AndCondition)
            && TagCondition.ValueEquals(other.TagCondition)
            && HierarchyGroupCondition.ValueEquals(other.HierarchyGroupCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrConditions);
        hash.AddValue(AndCondition);
        hash.AddValue(TagCondition);
        hash.AddValue(HierarchyGroupCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
