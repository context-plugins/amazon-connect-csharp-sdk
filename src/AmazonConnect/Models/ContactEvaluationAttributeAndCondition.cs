using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactEvaluationAttributeAndCondition
{
    /// <summary>
    /// A list of tag conditions to apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagConditions")]
    public IReadOnlyList<TagCondition>? TagConditions { get; init; }

    /// <summary>
    /// A list of attribute conditions to apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeConditions")]
    public IReadOnlyList<ContactEvaluationAttributeCondition>? AttributeConditions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactEvaluationAttributeAndCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagConditions.ValueEquals(other.TagConditions)
            && AttributeConditions.ValueEquals(other.AttributeConditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagConditions);
        hash.AddValue(AttributeConditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
