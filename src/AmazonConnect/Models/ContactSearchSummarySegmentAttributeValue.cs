using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactSearchSummarySegmentAttributeValue
{
    /// <summary>
    /// The value of a segment attribute represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueString")]
    public string? ValueString { get; init; }

    /// <summary>
    /// The key and value of a segment attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueMap")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? ValueMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactSearchSummarySegmentAttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ValueString.ValueEquals(other.ValueString)
            && ValueMap.ValueEquals(other.ValueMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ValueString);
        hash.AddValue(ValueMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
