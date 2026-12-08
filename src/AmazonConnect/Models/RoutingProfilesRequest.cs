using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfilesRequest
{
    /// <summary>
    /// The name of the routing profile. Must not be more than 127 characters.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the routing profile. Must not be more than 250 characters.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default outbound queue for the routing profile.
    /// </summary>
    [JsonPropertyName("DefaultOutboundQueueId")]
    public required string DefaultOutboundQueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The inbound queues associated with the routing profile. If no queue is added, the agent can make only outbound calls. The limit of 10 array members applies to the maximum number of RoutingProfileQueueConfig objects that can be passed during a CreateRoutingProfile API request. It is different from the quota of 50 queues per routing profile per instance that is listed in Connect Customer service quotas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueConfigs")]
    public IReadOnlyList<RoutingProfileQueueConfig>? QueueConfigs { get; init; }

    /// <summary>
    /// The manual assignment queues associated with the routing profile. If no queue is added, agents and supervisors can't pick or assign any contacts from this routing profile. The limit of 10 array members applies to the maximum number of RoutingProfileManualAssignmentQueueConfig objects that can be passed during a CreateRoutingProfile API request. It is different from the quota of 50 queues per routing profile per instance that is listed in Connect Customer service quotas. For voice contacts, manual assignment supports only agent-first callback contacts. Chat, email, and task contacts are fully s
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualAssignmentQueueConfigs")]
    public IReadOnlyList<RoutingProfileManualAssignmentQueueConfig>? ManualAssignmentQueueConfigs { get; init; }

    /// <summary>
    /// The channels that agents can handle in the Contact Control Panel (CCP) for this routing profile.
    /// </summary>
    [JsonPropertyName("MediaConcurrencies")]
    public required IReadOnlyList<MediaConcurrency> MediaConcurrencies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether agents with this routing profile will have their routing order calculated based on longest idle time or time since their last inbound contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentAvailabilityTimer")]
    public AgentAvailabilityTimerRoutingProfilesRequest? AgentAvailabilityTimer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && DefaultOutboundQueueId.ValueEquals(other.DefaultOutboundQueueId)
            && QueueConfigs.ValueEquals(other.QueueConfigs)
            && ManualAssignmentQueueConfigs.ValueEquals(other.ManualAssignmentQueueConfigs)
            && MediaConcurrencies.ValueEquals(other.MediaConcurrencies)
            && Tags.ValueEquals(other.Tags)
            && AgentAvailabilityTimer.ValueEquals(other.AgentAvailabilityTimer)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(DefaultOutboundQueueId);
        hash.AddValue(QueueConfigs);
        hash.AddValue(ManualAssignmentQueueConfigs);
        hash.AddValue(MediaConcurrencies);
        hash.AddValue(Tags);
        hash.AddValue(AgentAvailabilityTimer);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
