using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactOutboundChatRequest
{
    [JsonPropertyName("SourceEndpoint")]
    public required Endpoint SourceEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DestinationEndpoint")]
    public required Endpoint DestinationEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows. Attribute keys can include only alphanumeric, -, and _. This field can be used to show channel subtype, such as connect:SMS and connect:WhatsApp.
    /// </summary>
    [JsonPropertyName("SegmentAttributes")]
    public required IReadOnlyDictionary<string, SegmentAttributeValue> SegmentAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// A custom key-value pair using an attribute map. The attributes are standard Connect Customer attributes, and can be accessed in flows just like any other contact attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The identifier of the flow for the call. To see the ContactFlowId in the Connect Customer console user interface, on the navigation menu go to Routing, Contact Flows. Choose the flow. On the flow page, under the name of the flow, choose Show additional flow information. The ContactFlowId is the last part of the ARN, shown here in bold: arn:aws:connect:us-west-2:xxxxxxxxxxxx:instance/xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx/contact-flow/123ec456-a007-89c0-1234-xxxxxxxxxxxx
    /// </summary>
    [JsonPropertyName("ContactFlowId")]
    public required string ContactFlowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total duration of the newly started chat session. If not specified, the chat session duration defaults to 25 hour. The minimum configurable time is 60 minutes. The maximum configurable time is 10,080 minutes (7 days).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChatDurationInMinutes")]
    public int? ChatDurationInMinutes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantDetails")]
    public ParticipantDetails? ParticipantDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialSystemMessage")]
    public ChatMessage? InitialSystemMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialTemplatedSystemMessage")]
    public TemplatedMessageConfig? InitialTemplatedSystemMessage { get; init; }

    /// <summary>
    /// The unique identifier for an Connect Customer contact. This identifier is related to the contact starting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    /// <summary>
    /// The supported chat message content types. Supported types are: text/plain text/markdown application/json, application/vnd.amazonaws.connect.message.interactive application/vnd.amazonaws.connect.message.interactive.response Content types must always contain text/plain. You can then put any other supported type in the list. For example, all the following lists are valid because they contain text/plain: [text/plain, text/markdown, application/json] [text/markdown, text/plain] [text/plain, application/json, application/vnd.amazonaws.connect.message.interactive.response]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedMessagingContentTypes")]
    public IReadOnlyList<string>? SupportedMessagingContentTypes { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs. The token is valid for 7 days after creation. If a contact is already started, the contact ID is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactOutboundChatRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceEndpoint.ValueEquals(other.SourceEndpoint)
            && DestinationEndpoint.ValueEquals(other.DestinationEndpoint)
            && InstanceId.ValueEquals(other.InstanceId)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && Attributes.ValueEquals(other.Attributes)
            && ContactFlowId.ValueEquals(other.ContactFlowId)
            && ChatDurationInMinutes.ValueEquals(other.ChatDurationInMinutes)
            && ParticipantDetails.ValueEquals(other.ParticipantDetails)
            && InitialSystemMessage.ValueEquals(other.InitialSystemMessage)
            && InitialTemplatedSystemMessage.ValueEquals(other.InitialTemplatedSystemMessage)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && SupportedMessagingContentTypes.ValueEquals(other.SupportedMessagingContentTypes)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceEndpoint);
        hash.AddValue(DestinationEndpoint);
        hash.AddValue(InstanceId);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(Attributes);
        hash.AddValue(ContactFlowId);
        hash.AddValue(ChatDurationInMinutes);
        hash.AddValue(ParticipantDetails);
        hash.AddValue(InitialSystemMessage);
        hash.AddValue(InitialTemplatedSystemMessage);
        hash.AddValue(RelatedContactId);
        hash.AddValue(SupportedMessagingContentTypes);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
