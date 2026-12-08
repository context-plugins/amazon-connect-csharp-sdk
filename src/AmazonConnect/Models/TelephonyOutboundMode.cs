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
public record TelephonyOutboundMode
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressive")]
    public ProgressiveConfig? Progressive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictive")]
    public PredictiveConfig? Predictive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentless")]
    public IReadOnlyDictionary<string, JsonElement>? Agentless
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview")]
    public PreviewConfig? Preview { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TelephonyOutboundMode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Progressive.ValueEquals(other.Progressive)
            && Predictive.ValueEquals(other.Predictive)
            && Agentless.ValueEquals(other.Agentless)
            && Preview.ValueEquals(other.Preview)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Progressive);
        hash.AddValue(Predictive);
        hash.AddValue(Agentless);
        hash.AddValue(Preview);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
