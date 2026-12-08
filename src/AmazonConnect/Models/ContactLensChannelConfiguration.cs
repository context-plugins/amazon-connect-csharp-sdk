using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactLensChannelConfiguration
{
    /// <summary>
    /// The conversational analytics modes enabled for the channel. Valid values: RealTime – Real-time analysis is enabled during the contact. Voice channel only. PostContact – Post-contact analysis is enabled after the contact ends. Voice channel only. ContactLens – Conversational analytics is enabled for the contact. Chat channel only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalyticsModes")]
    public IReadOnlyList<string>? AnalyticsModes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactLensChannelConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalyticsModes.ValueEquals(other.AnalyticsModes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalyticsModes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
