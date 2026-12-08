using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfilesAssociateQueuesRequest
{
    /// <summary>
    /// The queues to associate with this routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueConfigs")]
    public IReadOnlyList<RoutingProfileQueueConfig>? QueueConfigs { get; init; }

    /// <summary>
    /// The manual assignment queues to associate with this routing profile. For voice contacts, manual assignment supports only agent-first callback contacts. Chat, email, and task contacts are fully supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualAssignmentQueueConfigs")]
    public IReadOnlyList<RoutingProfileManualAssignmentQueueConfig>? ManualAssignmentQueueConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfilesAssociateQueuesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueueConfigs.ValueEquals(other.QueueConfigs)
            && ManualAssignmentQueueConfigs.ValueEquals(other.ManualAssignmentQueueConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueueConfigs);
        hash.AddValue(ManualAssignmentQueueConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
