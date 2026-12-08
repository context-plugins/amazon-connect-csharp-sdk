using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PrimaryAttributeAccessControlConfigurationItem
{
    /// <summary>
    /// The item's primary attribute values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryAttributeValues")]
    public IReadOnlyList<PrimaryAttributeValue>? PrimaryAttributeValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrimaryAttributeAccessControlConfigurationItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryAttributeValues.ValueEquals(other.PrimaryAttributeValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryAttributeValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
