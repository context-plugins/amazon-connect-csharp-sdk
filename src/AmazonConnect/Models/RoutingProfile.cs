using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RoutingProfile
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The name of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileArn")]
    public string? RoutingProfileArn { get; init; }

    /// <summary>
    /// The identifier of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfileId")]
    public string? RoutingProfileId { get; init; }

    /// <summary>
    /// The description of the routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The channels agents can handle in the Contact Control Panel (CCP) for this routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaConcurrencies")]
    public IReadOnlyList<MediaConcurrency>? MediaConcurrencies { get; init; }

    /// <summary>
    /// The identifier of the default outbound queue for this routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultOutboundQueueId")]
    public string? DefaultOutboundQueueId { get; init; }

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
    /// The number of associated queues in routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAssociatedQueues")]
    public int? NumberOfAssociatedQueues { get; init; }

    /// <summary>
    /// The number of associated manual assignment queues in routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAssociatedManualAssignmentQueues")]
    public int? NumberOfAssociatedManualAssignmentQueues { get; init; }

    /// <summary>
    /// The number of associated users in routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAssociatedUsers")]
    public int? NumberOfAssociatedUsers { get; init; }

    /// <summary>
    /// Whether agents with this routing profile will have their routing order calculated based on time since their last inbound contact or longest idle time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentAvailabilityTimer")]
    public AgentAvailabilityTimer? AgentAvailabilityTimer { get; init; }

    /// <summary>
    /// The timestamp when this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    /// <summary>
    /// Whether this a default routing profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The IDs of the associated queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedQueueIds")]
    public IReadOnlyList<string>? AssociatedQueueIds { get; init; }

    /// <summary>
    /// The IDs of the associated manual assignment queues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedManualAssignmentQueueIds")]
    public IReadOnlyList<string>? AssociatedManualAssignmentQueueIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoutingProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && Name.ValueEquals(other.Name)
            && RoutingProfileArn.ValueEquals(other.RoutingProfileArn)
            && RoutingProfileId.ValueEquals(other.RoutingProfileId)
            && Description.ValueEquals(other.Description)
            && MediaConcurrencies.ValueEquals(other.MediaConcurrencies)
            && DefaultOutboundQueueId.ValueEquals(other.DefaultOutboundQueueId)
            && Tags.ValueEquals(other.Tags)
            && NumberOfAssociatedQueues.ValueEquals(other.NumberOfAssociatedQueues)
            && NumberOfAssociatedManualAssignmentQueues.ValueEquals(other.NumberOfAssociatedManualAssignmentQueues)
            && NumberOfAssociatedUsers.ValueEquals(other.NumberOfAssociatedUsers)
            && AgentAvailabilityTimer.ValueEquals(other.AgentAvailabilityTimer)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && IsDefault.ValueEquals(other.IsDefault)
            && AssociatedQueueIds.ValueEquals(other.AssociatedQueueIds)
            && AssociatedManualAssignmentQueueIds.ValueEquals(other.AssociatedManualAssignmentQueueIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(Name);
        hash.AddValue(RoutingProfileArn);
        hash.AddValue(RoutingProfileId);
        hash.AddValue(Description);
        hash.AddValue(MediaConcurrencies);
        hash.AddValue(DefaultOutboundQueueId);
        hash.AddValue(Tags);
        hash.AddValue(NumberOfAssociatedQueues);
        hash.AddValue(NumberOfAssociatedManualAssignmentQueues);
        hash.AddValue(NumberOfAssociatedUsers);
        hash.AddValue(AgentAvailabilityTimer);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(IsDefault);
        hash.AddValue(AssociatedQueueIds);
        hash.AddValue(AssociatedManualAssignmentQueueIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
