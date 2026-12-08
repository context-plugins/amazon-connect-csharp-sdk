using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AppflowIntegration
{
    [JsonPropertyName("FlowDefinition")]
    public required FlowDefinition FlowDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Batches in workflow of type APPFLOW_INTEGRATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Batches")]
    public IReadOnlyList<Batch>? Batches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppflowIntegration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowDefinition.ValueEquals(other.FlowDefinition)
            && Batches.ValueEquals(other.Batches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowDefinition);
        hash.AddValue(Batches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
