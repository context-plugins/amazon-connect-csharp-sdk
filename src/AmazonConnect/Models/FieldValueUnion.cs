using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldValueUnion
{
    /// <summary>
    /// A Boolean number value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BooleanValue")]
    public bool? BooleanValue { get; init; }

    /// <summary>
    /// A Double number value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleValue")]
    public double? DoubleValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmptyValue")]
    public IReadOnlyDictionary<string, JsonElement>? EmptyValue
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// String value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringValue")]
    public string? StringValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldValueUnion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BooleanValue.ValueEquals(other.BooleanValue)
            && DoubleValue.ValueEquals(other.DoubleValue)
            && EmptyValue.ValueEquals(other.EmptyValue)
            && StringValue.ValueEquals(other.StringValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BooleanValue);
        hash.AddValue(DoubleValue);
        hash.AddValue(EmptyValue);
        hash.AddValue(StringValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
