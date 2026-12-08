using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record IframeConfig
{
    /// <summary>
    /// The list of features that are allowed in the iframe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Allow")]
    public IReadOnlyList<string>? Allow { get; init; }

    /// <summary>
    /// The list of sandbox attributes for the iframe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sandbox")]
    public IReadOnlyList<string>? Sandbox { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IframeConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Allow.ValueEquals(other.Allow)
            && Sandbox.ValueEquals(other.Sandbox)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Allow);
        hash.AddValue(Sandbox);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
