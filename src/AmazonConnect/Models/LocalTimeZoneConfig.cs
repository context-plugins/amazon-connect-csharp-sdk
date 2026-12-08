using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record LocalTimeZoneConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultTimeZone")]
    public string? DefaultTimeZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localTimeZoneDetection")]
    public IReadOnlyList<string>? LocalTimeZoneDetection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localTimeZoneDetectionScope")]
    public string? LocalTimeZoneDetectionScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocalTimeZoneConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultTimeZone.ValueEquals(other.DefaultTimeZone)
            && LocalTimeZoneDetection.ValueEquals(other.LocalTimeZoneDetection)
            && LocalTimeZoneDetectionScope.ValueEquals(other.LocalTimeZoneDetectionScope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultTimeZone);
        hash.AddValue(LocalTimeZoneDetection);
        hash.AddValue(LocalTimeZoneDetectionScope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
