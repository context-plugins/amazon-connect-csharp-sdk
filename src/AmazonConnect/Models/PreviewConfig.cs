using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PreviewConfig
{
    [JsonPropertyName("bandwidthAllocation")]
    public required double BandwidthAllocation { get; init; }

    [JsonPropertyName("timeoutConfig")]
    public required TimeoutConfig TimeoutConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentActions")]
    public IReadOnlyList<string>? AgentActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PreviewConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BandwidthAllocation.ValueEquals(other.BandwidthAllocation)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && AgentActions.ValueEquals(other.AgentActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BandwidthAllocation);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(AgentActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
