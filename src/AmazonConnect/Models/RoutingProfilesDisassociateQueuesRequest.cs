using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RoutingProfilesDisassociateQueuesRequest
{
    /// <summary>
    /// The queues to disassociate from this routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueReferences")]
    public IReadOnlyList<RoutingProfileQueueReference>? QueueReferences { get; init; }

    /// <summary>
    /// The manual assignment queues to disassociate with this routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualAssignmentQueueReferences")]
    public IReadOnlyList<RoutingProfileQueueReference>? ManualAssignmentQueueReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfilesDisassociateQueuesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueueReferences.ValueEquals(other.QueueReferences)
            && ManualAssignmentQueueReferences.ValueEquals(other.ManualAssignmentQueueReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueueReferences);
        hash.AddValue(ManualAssignmentQueueReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
