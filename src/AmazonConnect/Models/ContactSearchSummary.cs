using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactSearchSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier of the contact summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// If this contact is related to other contacts, this is the ID of the initial contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialContactId")]
    public string? InitialContactId { get; init; }

    /// <summary>
    /// If this contact is not the first contact, this is the ID of the previous contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousContactId")]
    public string? PreviousContactId { get; init; }

    /// <summary>
    /// Indicates how the contact was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationMethod")]
    public InitiationMethod? InitiationMethod { get; init; }

    /// <summary>
    /// How the contact reached your contact center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public ChannelAmazonConnectServiceContactsApi? Channel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueInfo")]
    public ContactSearchSummaryQueueInfo? QueueInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentInfo")]
    public ContactSearchSummaryAgentInfo? AgentInfo { get; init; }

    /// <summary>
    /// The date and time this contact was initiated, in UTC time. For INBOUND, this is when the contact arrived. For OUTBOUND, this is when the agent began dialing. For CALLBACK, this is when the callback contact was created. For TRANSFER and QUEUE_TRANSFER, this is when the transfer was initiated. For API, this is when the request arrived. For EXTERNAL_OUTBOUND, this is when the agent started dialing the external participant. For MONITOR, this is when the supervisor started listening to a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationTimestamp")]
    public DateTimeOffset? InitiationTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the customer endpoint disconnected from Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectTimestamp")]
    public DateTimeOffset? DisconnectTimestamp { get; init; }

    /// <summary>
    /// The timestamp, in Unix epoch time format, at which to start running the inbound flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledTimestamp")]
    public DateTimeOffset? ScheduledTimestamp { get; init; }

    /// <summary>
    /// Set of segment attributes for a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, ContactSearchSummarySegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Indicates name of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingCriteria")]
    public RoutingCriteria? RoutingCriteria { get; init; }

    /// <summary>
    /// Tags associated with the contact. This contains both Amazon Web Services generated and user-defined tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalResiliencyMetadata")]
    public GlobalResiliencyMetadata? GlobalResiliencyMetadata { get; init; }

    /// <summary>
    /// Information about the AI agents involved in the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgentInfo")]
    public IReadOnlyList<ContactSearchSummaryAiAgentInfo>? AiAgentInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && InitialContactId.ValueEquals(other.InitialContactId)
            && PreviousContactId.ValueEquals(other.PreviousContactId)
            && InitiationMethod.ValueEquals(other.InitiationMethod)
            && Channel.ValueEquals(other.Channel)
            && QueueInfo.ValueEquals(other.QueueInfo)
            && AgentInfo.ValueEquals(other.AgentInfo)
            && InitiationTimestamp.ValueEquals(other.InitiationTimestamp)
            && DisconnectTimestamp.ValueEquals(other.DisconnectTimestamp)
            && ScheduledTimestamp.ValueEquals(other.ScheduledTimestamp)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && Name.ValueEquals(other.Name)
            && RoutingCriteria.ValueEquals(other.RoutingCriteria)
            && Tags.ValueEquals(other.Tags)
            && GlobalResiliencyMetadata.ValueEquals(other.GlobalResiliencyMetadata)
            && AiAgentInfo.ValueEquals(other.AiAgentInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(InitialContactId);
        hash.AddValue(PreviousContactId);
        hash.AddValue(InitiationMethod);
        hash.AddValue(Channel);
        hash.AddValue(QueueInfo);
        hash.AddValue(AgentInfo);
        hash.AddValue(InitiationTimestamp);
        hash.AddValue(DisconnectTimestamp);
        hash.AddValue(ScheduledTimestamp);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(Name);
        hash.AddValue(RoutingCriteria);
        hash.AddValue(Tags);
        hash.AddValue(GlobalResiliencyMetadata);
        hash.AddValue(AiAgentInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
