using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CategoriesAttributeAndCondition
{
    /// <summary>
    /// A list of tag conditions. All of the tag conditions must be met for the condition to match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagConditions")]
    public IReadOnlyList<TagCondition>? TagConditions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CategoriesAttributeAndCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagConditions.ValueEquals(other.TagConditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagConditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
