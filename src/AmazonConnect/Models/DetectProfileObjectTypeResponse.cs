using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DetectProfileObjectTypeResponse
{
    /// <summary>
    /// Detected ProfileObjectType mappings from given objects. A maximum of one mapping is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectedProfileObjectTypes")]
    public IReadOnlyList<DetectedProfileObjectType>? DetectedProfileObjectTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectProfileObjectTypeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectedProfileObjectTypes.ValueEquals(other.DetectedProfileObjectTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectedProfileObjectTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
