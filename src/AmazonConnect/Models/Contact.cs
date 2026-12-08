using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Contact
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier for the contact.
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
    /// This is the root contactId which is used as a unique identifier for all subsequent contacts in a contact tree.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactAssociationId")]
    public string? ContactAssociationId { get; init; }

    /// <summary>
    /// Indicates how the contact was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationMethod")]
    public InitiationMethod? InitiationMethod { get; init; }

    /// <summary>
    /// The name of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// How the contact reached your contact center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channel")]
    public ChannelAmazonConnectServiceContactsApi? Channel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueInfo")]
    public QueueInfo? QueueInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentInfo")]
    public AgentInfo? AgentInfo { get; init; }

    /// <summary>
    /// The date and time this contact was initiated, in UTC time. For INBOUND, this is when the contact arrived. For OUTBOUND, this is when the agent began dialing. For CALLBACK, this is when the callback contact was created. For TRANSFER and QUEUE_TRANSFER, this is when the transfer was initiated. For API, this is when the request arrived. For EXTERNAL_OUTBOUND, this is when the agent started dialing the external participant. For MONITOR, this is when the supervisor started listening to a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiationTimestamp")]
    public DateTimeOffset? InitiationTimestamp { get; init; }

    /// <summary>
    /// The date and time that the customer endpoint disconnected from the current contact, in UTC time. In transfer scenarios, the DisconnectTimestamp of the previous contact indicates the date and time when that contact ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectTimestamp")]
    public DateTimeOffset? DisconnectTimestamp { get; init; }

    /// <summary>
    /// The timestamp when contact was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the contact was last paused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastPausedTimestamp")]
    public DateTimeOffset? LastPausedTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the contact was last resumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastResumedTimestamp")]
    public DateTimeOffset? LastResumedTimestamp { get; init; }

    /// <summary>
    /// The timestamp when ringing started for a campaign call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RingStartTimestamp")]
    public DateTimeOffset? RingStartTimestamp { get; init; }

    /// <summary>
    /// Total pause count for a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalPauseCount")]
    public int? TotalPauseCount { get; init; }

    /// <summary>
    /// Total pause duration for a contact in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalPauseDurationInSeconds")]
    public int? TotalPauseDurationInSeconds { get; init; }

    /// <summary>
    /// The timestamp, in Unix epoch time format, at which to start running the inbound flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledTimestamp")]
    public DateTimeOffset? ScheduledTimestamp { get; init; }

    /// <summary>
    /// The contactId that is related to this contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WisdomInfo")]
    public WisdomInfo? WisdomInfo { get; init; }

    /// <summary>
    /// The customer's identification number. For example, the CustomerId may be a customer number from your CRM. You can create a Lambda function to pull the unique customer ID of the caller from your CRM system. If you enable Connect Customer Voice ID capability, this attribute is populated with the CustomerSpeakerId of the caller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerId")]
    public string? CustomerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerEndpoint")]
    public EndpointInfo? CustomerEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemEndpoint")]
    public EndpointInfo? SystemEndpoint { get; init; }

    /// <summary>
    /// An integer that represents the queue time adjust to be applied to the contact, in seconds (longer / larger queue time are routed preferentially). Cannot be specified if the QueuePriority is specified. Must be statically defined and a valid integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueTimeAdjustmentSeconds")]
    public int? QueueTimeAdjustmentSeconds { get; init; }

    /// <summary>
    /// An integer that represents the queue priority to be applied to the contact (lower priorities are routed preferentially). Cannot be specified if the QueueTimeAdjustmentSeconds is specified. Must be statically defined, must be larger than zero, and a valid integer value. Default Value is 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueuePriority")]
    public int? QueuePriority { get; init; }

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

    /// <summary>
    /// The timestamp when customer endpoint connected to Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedToSystemTimestamp")]
    public DateTimeOffset? ConnectedToSystemTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingCriteria")]
    public RoutingCriteria? RoutingCriteria { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Customer")]
    public Customer? Customer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Campaign")]
    public Campaign? Campaign { get; init; }

    /// <summary>
    /// Indicates how an outbound campaign call is actually disposed if the contact is connected to Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnsweringMachineDetectionStatus")]
    public AnsweringMachineDetectionStatus? AnsweringMachineDetectionStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerVoiceActivity")]
    public CustomerVoiceActivity? CustomerVoiceActivity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QualityMetrics")]
    public QualityMetrics? QualityMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChatMetrics")]
    public ChatMetrics? ChatMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectDetails")]
    public DisconnectDetails? DisconnectDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalEmailRecipients")]
    public AdditionalEmailRecipients? AdditionalEmailRecipients { get; init; }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments using an attribute map. The attributes are standard Connect Customer attributes and can be accessed in flows. Attribute keys can include only alphanumeric, -, and _ characters. This field can be used to show channel subtype. For example, connect:Guide or connect:SMS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If recording was enabled, this is information about the recordings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Recordings")]
    public IReadOnlyList<RecordingInfo>? Recordings { get; init; }

    /// <summary>
    /// The disconnect reason for the contact. For a list and description of all the possible disconnect reasons by channel, see DisconnectReason under ContactTraceRecord in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectReason")]
    public string? DisconnectReason { get; init; }

    /// <summary>
    /// Information about the contact evaluations where the key is the FormId, which is a unique identifier for the form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactEvaluations")]
    public IReadOnlyDictionary<string, ContactEvaluation>? ContactEvaluations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskTemplateInfo")]
    public TaskTemplateInfoV2? TaskTemplateInfo { get; init; }

    /// <summary>
    /// A list of cases associated with the contact. This field is populated when one or more cases have been linked to the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cases")]
    public IReadOnlyList<CaseEntry>? Cases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactDetails")]
    public ContactDetails? ContactDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundStrategy")]
    public OutboundStrategy? OutboundStrategy { get; init; }

    /// <summary>
    /// The attributes of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// List of next contact entries for the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextContacts")]
    public IReadOnlyList<NextContactEntry>? NextContacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalResiliencyMetadata")]
    public GlobalResiliencyMetadata? GlobalResiliencyMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactLens")]
    public ContactLens? ContactLens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Contact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && InitialContactId.ValueEquals(other.InitialContactId)
            && PreviousContactId.ValueEquals(other.PreviousContactId)
            && ContactAssociationId.ValueEquals(other.ContactAssociationId)
            && InitiationMethod.ValueEquals(other.InitiationMethod)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Channel.ValueEquals(other.Channel)
            && QueueInfo.ValueEquals(other.QueueInfo)
            && AgentInfo.ValueEquals(other.AgentInfo)
            && InitiationTimestamp.ValueEquals(other.InitiationTimestamp)
            && DisconnectTimestamp.ValueEquals(other.DisconnectTimestamp)
            && LastUpdateTimestamp.ValueEquals(other.LastUpdateTimestamp)
            && LastPausedTimestamp.ValueEquals(other.LastPausedTimestamp)
            && LastResumedTimestamp.ValueEquals(other.LastResumedTimestamp)
            && RingStartTimestamp.ValueEquals(other.RingStartTimestamp)
            && TotalPauseCount.ValueEquals(other.TotalPauseCount)
            && TotalPauseDurationInSeconds.ValueEquals(other.TotalPauseDurationInSeconds)
            && ScheduledTimestamp.ValueEquals(other.ScheduledTimestamp)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && WisdomInfo.ValueEquals(other.WisdomInfo)
            && CustomerId.ValueEquals(other.CustomerId)
            && CustomerEndpoint.ValueEquals(other.CustomerEndpoint)
            && SystemEndpoint.ValueEquals(other.SystemEndpoint)
            && QueueTimeAdjustmentSeconds.ValueEquals(other.QueueTimeAdjustmentSeconds)
            && QueuePriority.ValueEquals(other.QueuePriority)
            && Tags.ValueEquals(other.Tags)
            && ConnectedToSystemTimestamp.ValueEquals(other.ConnectedToSystemTimestamp)
            && RoutingCriteria.ValueEquals(other.RoutingCriteria)
            && Customer.ValueEquals(other.Customer)
            && Campaign.ValueEquals(other.Campaign)
            && AnsweringMachineDetectionStatus.ValueEquals(other.AnsweringMachineDetectionStatus)
            && CustomerVoiceActivity.ValueEquals(other.CustomerVoiceActivity)
            && QualityMetrics.ValueEquals(other.QualityMetrics)
            && ChatMetrics.ValueEquals(other.ChatMetrics)
            && DisconnectDetails.ValueEquals(other.DisconnectDetails)
            && AdditionalEmailRecipients.ValueEquals(other.AdditionalEmailRecipients)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && Recordings.ValueEquals(other.Recordings)
            && DisconnectReason.ValueEquals(other.DisconnectReason)
            && ContactEvaluations.ValueEquals(other.ContactEvaluations)
            && TaskTemplateInfo.ValueEquals(other.TaskTemplateInfo)
            && Cases.ValueEquals(other.Cases)
            && ContactDetails.ValueEquals(other.ContactDetails)
            && OutboundStrategy.ValueEquals(other.OutboundStrategy)
            && Attributes.ValueEquals(other.Attributes)
            && NextContacts.ValueEquals(other.NextContacts)
            && GlobalResiliencyMetadata.ValueEquals(other.GlobalResiliencyMetadata)
            && ContactLens.ValueEquals(other.ContactLens)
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
        hash.AddValue(ContactAssociationId);
        hash.AddValue(InitiationMethod);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Channel);
        hash.AddValue(QueueInfo);
        hash.AddValue(AgentInfo);
        hash.AddValue(InitiationTimestamp);
        hash.AddValue(DisconnectTimestamp);
        hash.AddValue(LastUpdateTimestamp);
        hash.AddValue(LastPausedTimestamp);
        hash.AddValue(LastResumedTimestamp);
        hash.AddValue(RingStartTimestamp);
        hash.AddValue(TotalPauseCount);
        hash.AddValue(TotalPauseDurationInSeconds);
        hash.AddValue(ScheduledTimestamp);
        hash.AddValue(RelatedContactId);
        hash.AddValue(WisdomInfo);
        hash.AddValue(CustomerId);
        hash.AddValue(CustomerEndpoint);
        hash.AddValue(SystemEndpoint);
        hash.AddValue(QueueTimeAdjustmentSeconds);
        hash.AddValue(QueuePriority);
        hash.AddValue(Tags);
        hash.AddValue(ConnectedToSystemTimestamp);
        hash.AddValue(RoutingCriteria);
        hash.AddValue(Customer);
        hash.AddValue(Campaign);
        hash.AddValue(AnsweringMachineDetectionStatus);
        hash.AddValue(CustomerVoiceActivity);
        hash.AddValue(QualityMetrics);
        hash.AddValue(ChatMetrics);
        hash.AddValue(DisconnectDetails);
        hash.AddValue(AdditionalEmailRecipients);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(Recordings);
        hash.AddValue(DisconnectReason);
        hash.AddValue(ContactEvaluations);
        hash.AddValue(TaskTemplateInfo);
        hash.AddValue(Cases);
        hash.AddValue(ContactDetails);
        hash.AddValue(OutboundStrategy);
        hash.AddValue(Attributes);
        hash.AddValue(NextContacts);
        hash.AddValue(GlobalResiliencyMetadata);
        hash.AddValue(ContactLens);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
