using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AgentInfo
{
    /// <summary>
    /// The identifier of the agent who accepted the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The timestamp when the contact was accepted by the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptedByAgentTimestamp")]
    public DateTimeOffset? AcceptedByAgentTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the agent finished previewing the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviewEndTimestamp")]
    public DateTimeOffset? PreviewEndTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the contact was connected to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedToAgentTimestamp")]
    public DateTimeOffset? ConnectedToAgentTimestamp { get; init; }

    /// <summary>
    /// Agent pause duration for a contact in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentPauseDurationInSeconds")]
    public int? AgentPauseDurationInSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroups")]
    public HierarchyGroups? HierarchyGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceInfo")]
    public DeviceInfo? DeviceInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public ParticipantCapabilities? Capabilities { get; init; }

    /// <summary>
    /// The difference in time, in whole seconds, between AfterContactWorkStartTimestamp and AfterContactWorkEndTimestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterContactWorkDuration")]
    public int? AfterContactWorkDuration { get; init; }

    /// <summary>
    /// The date and time when the agent started doing After Contact Work for the contact, in UTC time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterContactWorkStartTimestamp")]
    public DateTimeOffset? AfterContactWorkStartTimestamp { get; init; }

    /// <summary>
    /// The date and time when the agent ended After Contact Work for the contact, in UTC time. In cases when agent finishes doing AfterContactWork for chat contacts and switches their activity status to offline or equivalent without clearing the contact in CCP, discrepancies may be noticed for AfterContactWorkEndTimestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterContactWorkEndTimestamp")]
    public DateTimeOffset? AfterContactWorkEndTimestamp { get; init; }

    /// <summary>
    /// The total hold duration in seconds initiated by the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentInitiatedHoldDuration")]
    public int? AgentInitiatedHoldDuration { get; init; }

    /// <summary>
    /// List of StateTransition for a supervisor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitions")]
    public IReadOnlyList<StateTransition>? StateTransitions { get; init; }

    /// <summary>
    /// The voice enhancement mode used by the agent as the call is ending. Valid values: VOICE_ISOLATION | NOISE_SUPPRESSION | NONE. A value of null indicates this mode has not yet been set for this user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VoiceEnhancementMode")]
    public VoiceEnhancementModeAmazonConnectServiceContactsApi? VoiceEnhancementMode { get; init; }

    /// <summary>
    /// The Region where the agent was active when they handled the contact. For Amazon Connect Global Resiliency instances enabled for global routing, this indicates the Region in which the agent's session was established at the time of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveRegion")]
    public string? ActiveRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && AcceptedByAgentTimestamp.ValueEquals(other.AcceptedByAgentTimestamp)
            && PreviewEndTimestamp.ValueEquals(other.PreviewEndTimestamp)
            && ConnectedToAgentTimestamp.ValueEquals(other.ConnectedToAgentTimestamp)
            && AgentPauseDurationInSeconds.ValueEquals(other.AgentPauseDurationInSeconds)
            && HierarchyGroups.ValueEquals(other.HierarchyGroups)
            && DeviceInfo.ValueEquals(other.DeviceInfo)
            && Capabilities.ValueEquals(other.Capabilities)
            && AfterContactWorkDuration.ValueEquals(other.AfterContactWorkDuration)
            && AfterContactWorkStartTimestamp.ValueEquals(other.AfterContactWorkStartTimestamp)
            && AfterContactWorkEndTimestamp.ValueEquals(other.AfterContactWorkEndTimestamp)
            && AgentInitiatedHoldDuration.ValueEquals(other.AgentInitiatedHoldDuration)
            && StateTransitions.ValueEquals(other.StateTransitions)
            && VoiceEnhancementMode.ValueEquals(other.VoiceEnhancementMode)
            && ActiveRegion.ValueEquals(other.ActiveRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(AcceptedByAgentTimestamp);
        hash.AddValue(PreviewEndTimestamp);
        hash.AddValue(ConnectedToAgentTimestamp);
        hash.AddValue(AgentPauseDurationInSeconds);
        hash.AddValue(HierarchyGroups);
        hash.AddValue(DeviceInfo);
        hash.AddValue(Capabilities);
        hash.AddValue(AfterContactWorkDuration);
        hash.AddValue(AfterContactWorkStartTimestamp);
        hash.AddValue(AfterContactWorkEndTimestamp);
        hash.AddValue(AgentInitiatedHoldDuration);
        hash.AddValue(StateTransitions);
        hash.AddValue(VoiceEnhancementMode);
        hash.AddValue(ActiveRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
