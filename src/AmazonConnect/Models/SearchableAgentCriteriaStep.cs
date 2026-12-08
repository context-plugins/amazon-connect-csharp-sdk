using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SearchableAgentCriteriaStep
{
    /// <summary>
    /// The identifiers of agents used in preferred agents matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentIds")]
    public IReadOnlyList<string>? AgentIds { get; init; }

    /// <summary>
    /// The match type combining multiple agent criteria steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchType")]
    public MatchTypeSearchableAgentCriteriaStep? MatchType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchableAgentCriteriaStep? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentIds.ValueEquals(other.AgentIds)
            && MatchType.ValueEquals(other.MatchType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentIds);
        hash.AddValue(MatchType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
