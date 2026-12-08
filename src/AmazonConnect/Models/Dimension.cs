using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Dimension
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileAttributes")]
    public ProfileAttributes? ProfileAttributes { get; init; }

    /// <summary>
    /// Object that holds the calculated attributes to segment on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalculatedAttributes")]
    public IReadOnlyDictionary<string, CalculatedAttributeDimension>? CalculatedAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Dimension? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileAttributes.ValueEquals(other.ProfileAttributes)
            && CalculatedAttributes.ValueEquals(other.CalculatedAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileAttributes);
        hash.AddValue(CalculatedAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
