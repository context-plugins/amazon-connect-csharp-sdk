using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AdditionalSearchKey
{
    /// <summary>
    /// A searchable identifier of a customer profile.
    /// </summary>
    [JsonPropertyName("KeyName")]
    public required string KeyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key values.
    /// </summary>
    [JsonPropertyName("Values")]
    public required IReadOnlyList<string> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdditionalSearchKey? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyName.ValueEquals(other.KeyName)
            && Values.ValueEquals(other.Values)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyName);
        hash.AddValue(Values);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
