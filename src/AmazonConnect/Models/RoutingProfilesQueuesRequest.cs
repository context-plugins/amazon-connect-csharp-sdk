using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfilesQueuesRequest
{
    /// <summary>
    /// The queues to be updated for this routing profile. Queues must first be associated to the routing profile. You can do this using AssociateRoutingProfileQueues.
    /// </summary>
    [JsonPropertyName("QueueConfigs")]
    public required IReadOnlyList<RoutingProfileQueueConfig> QueueConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfilesQueuesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueueConfigs.ValueEquals(other.QueueConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueueConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
