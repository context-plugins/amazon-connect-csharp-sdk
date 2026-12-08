using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PredictiveConfig
{
    [JsonPropertyName("bandwidthAllocation")]
    public required double BandwidthAllocation { get; init; }

    /// <summary>
    /// Pacing strategies the dialer enforces simultaneously.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pacingStrategies")]
    public IReadOnlyList<PacingStrategy>? PacingStrategies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredictiveConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BandwidthAllocation.ValueEquals(other.BandwidthAllocation)
            && PacingStrategies.ValueEquals(other.PacingStrategies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BandwidthAllocation);
        hash.AddValue(PacingStrategies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
