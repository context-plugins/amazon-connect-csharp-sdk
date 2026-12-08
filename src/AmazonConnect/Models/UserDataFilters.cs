using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserDataFilters
{
    /// <summary>
    /// A list of up to 100 queues or ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Queues")]
    public IReadOnlyList<string>? Queues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactFilter")]
    public ContactFilter? ContactFilter { get; init; }

    /// <summary>
    /// A list of up to 100 routing profile IDs or ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfiles")]
    public IReadOnlyList<string>? RoutingProfiles { get; init; }

    /// <summary>
    /// A list of up to 100 agent IDs or ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Agents")]
    public IReadOnlyList<string>? Agents { get; init; }

    /// <summary>
    /// A UserHierarchyGroup ID or ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserHierarchyGroups")]
    public IReadOnlyList<string>? UserHierarchyGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserDataFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Queues.ValueEquals(other.Queues)
            && ContactFilter.ValueEquals(other.ContactFilter)
            && RoutingProfiles.ValueEquals(other.RoutingProfiles)
            && Agents.ValueEquals(other.Agents)
            && UserHierarchyGroups.ValueEquals(other.UserHierarchyGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Queues);
        hash.AddValue(ContactFilter);
        hash.AddValue(RoutingProfiles);
        hash.AddValue(Agents);
        hash.AddValue(UserHierarchyGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
