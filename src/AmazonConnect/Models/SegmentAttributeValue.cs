using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SegmentAttributeValue
{
    /// <summary>
    /// The value of a segment attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueString")]
    public string? ValueString { get; init; }

    /// <summary>
    /// The value of a segment attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueMap")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? ValueMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The value of a segment attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueInteger")]
    public int? ValueInteger { get; init; }

    /// <summary>
    /// The value of a segment attribute. This is only supported for system-defined attributes, not for user-defined attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueList")]
    public IReadOnlyList<SegmentAttributeValue>? ValueList { get; init; }

    /// <summary>
    /// The value of a segment attribute that has to be a valid ARN. This is only supported for system-defined attributes, not for user-defined attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueArn")]
    public string? ValueArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SegmentAttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ValueString.ValueEquals(other.ValueString)
            && ValueMap.ValueEquals(other.ValueMap)
            && ValueInteger.ValueEquals(other.ValueInteger)
            && ValueList.ValueEquals(other.ValueList)
            && ValueArn.ValueEquals(other.ValueArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ValueString);
        hash.AddValue(ValueMap);
        hash.AddValue(ValueInteger);
        hash.AddValue(ValueList);
        hash.AddValue(ValueArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
