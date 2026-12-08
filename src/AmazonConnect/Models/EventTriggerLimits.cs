using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EventTriggerLimits
{
    /// <summary>
    /// In milliseconds. Specifies that an event will only trigger the destination if it is processed within a certain latency period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventExpiration")]
    public int? EventExpiration { get; init; }

    /// <summary>
    /// A list of time periods during which the limits apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Periods")]
    public IReadOnlyList<Period>? Periods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventTriggerLimits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventExpiration.ValueEquals(other.EventExpiration)
            && Periods.ValueEquals(other.Periods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventExpiration);
        hash.AddValue(Periods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
