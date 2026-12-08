using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CasesFieldValueUnion
{
    /// <summary>
    /// String value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// Can be either null, or have a Double number value type. Only one value can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doubleValue")]
    public double? DoubleValue { get; init; }

    /// <summary>
    /// Can be either null, or have a Boolean value type. Only one value can be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("booleanValue")]
    public bool? BooleanValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emptyValue")]
    public IReadOnlyDictionary<string, JsonElement>? EmptyValue
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Represents the user that performed the audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userArnValue")]
    public string? UserArnValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CasesFieldValueUnion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StringValue.ValueEquals(other.StringValue)
            && DoubleValue.ValueEquals(other.DoubleValue)
            && BooleanValue.ValueEquals(other.BooleanValue)
            && EmptyValue.ValueEquals(other.EmptyValue)
            && UserArnValue.ValueEquals(other.UserArnValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StringValue);
        hash.AddValue(DoubleValue);
        hash.AddValue(BooleanValue);
        hash.AddValue(EmptyValue);
        hash.AddValue(UserArnValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
