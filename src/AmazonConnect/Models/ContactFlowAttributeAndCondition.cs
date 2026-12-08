using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactFlowAttributeAndCondition
{
    /// <summary>
    /// Tag-based conditions for contact flow filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagConditions")]
    public IReadOnlyList<TagCondition>? TagConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFlowTypeCondition")]
    public ContactFlowTypeCondition? ContactFlowTypeCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactFlowAttributeAndCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagConditions.ValueEquals(other.TagConditions)
            && ContactFlowTypeCondition.ValueEquals(other.ContactFlowTypeCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagConditions);
        hash.AddValue(ContactFlowTypeCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
