using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record SearchCriteria
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameCriteria? Name { get; init; }

    /// <summary>
    /// The identifiers of agents who handled the contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentIds")]
    public IReadOnlyList<string>? AgentIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentHierarchyGroups")]
    public AgentHierarchyGroups? AgentHierarchyGroups { get; init; }

    /// <summary>
    /// The list of channels associated with contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channels")]
    public IReadOnlyList<ChannelSearchCriteria>? Channels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactAnalysis")]
    public ContactAnalysis? ContactAnalysis { get; init; }

    /// <summary>
    /// The list of initiation methods associated with contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationMethods")]
    public IReadOnlyList<InitiationMethodSearchCriteria>? InitiationMethods { get; init; }

    /// <summary>
    /// The list of queue IDs associated with contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueIds")]
    public IReadOnlyList<string>? QueueIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingCriteria")]
    public SearchableRoutingCriteria? RoutingCriteria { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalTimeRange")]
    public SearchContactsAdditionalTimeRange? AdditionalTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchableContactAttributes")]
    public SearchableContactAttributes? SearchableContactAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchableSegmentAttributes")]
    public SearchableSegmentAttributes? SearchableSegmentAttributes { get; init; }

    /// <summary>
    /// The list of active regions for contacts in ACGR instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveRegions")]
    public IReadOnlyList<string>? ActiveRegions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactTags")]
    public ControlPlaneTagFilter? ContactTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgents")]
    public AiAgentsCriteria? AiAgents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AgentIds.ValueEquals(other.AgentIds)
            && AgentHierarchyGroups.ValueEquals(other.AgentHierarchyGroups)
            && Channels.ValueEquals(other.Channels)
            && ContactAnalysis.ValueEquals(other.ContactAnalysis)
            && InitiationMethods.ValueEquals(other.InitiationMethods)
            && QueueIds.ValueEquals(other.QueueIds)
            && RoutingCriteria.ValueEquals(other.RoutingCriteria)
            && AdditionalTimeRange.ValueEquals(other.AdditionalTimeRange)
            && SearchableContactAttributes.ValueEquals(other.SearchableContactAttributes)
            && SearchableSegmentAttributes.ValueEquals(other.SearchableSegmentAttributes)
            && ActiveRegions.ValueEquals(other.ActiveRegions)
            && ContactTags.ValueEquals(other.ContactTags)
            && AiAgents.ValueEquals(other.AiAgents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AgentIds);
        hash.AddValue(AgentHierarchyGroups);
        hash.AddValue(Channels);
        hash.AddValue(ContactAnalysis);
        hash.AddValue(InitiationMethods);
        hash.AddValue(QueueIds);
        hash.AddValue(RoutingCriteria);
        hash.AddValue(AdditionalTimeRange);
        hash.AddValue(SearchableContactAttributes);
        hash.AddValue(SearchableSegmentAttributes);
        hash.AddValue(ActiveRegions);
        hash.AddValue(ContactTags);
        hash.AddValue(AiAgents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
