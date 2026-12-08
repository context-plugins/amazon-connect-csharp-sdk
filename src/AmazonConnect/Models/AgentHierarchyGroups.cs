using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AgentHierarchyGroups
{
    /// <summary>
    /// The identifiers for level 1 hierarchy groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L1Ids")]
    public IReadOnlyList<string>? L1Ids { get; init; }

    /// <summary>
    /// The identifiers for level 2 hierarchy groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L2Ids")]
    public IReadOnlyList<string>? L2Ids { get; init; }

    /// <summary>
    /// The identifiers for level 3 hierarchy groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L3Ids")]
    public IReadOnlyList<string>? L3Ids { get; init; }

    /// <summary>
    /// The identifiers for level 4 hierarchy groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L4Ids")]
    public IReadOnlyList<string>? L4Ids { get; init; }

    /// <summary>
    /// The identifiers for level 5 hierarchy groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L5Ids")]
    public IReadOnlyList<string>? L5Ids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentHierarchyGroups? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return L1Ids.ValueEquals(other.L1Ids)
            && L2Ids.ValueEquals(other.L2Ids)
            && L3Ids.ValueEquals(other.L3Ids)
            && L4Ids.ValueEquals(other.L4Ids)
            && L5Ids.ValueEquals(other.L5Ids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(L1Ids);
        hash.AddValue(L2Ids);
        hash.AddValue(L3Ids);
        hash.AddValue(L4Ids);
        hash.AddValue(L5Ids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
