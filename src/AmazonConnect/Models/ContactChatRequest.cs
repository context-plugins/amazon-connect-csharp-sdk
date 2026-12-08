using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactChatRequest
{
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
    /// The identifier of the flow for initiating the chat. To see the ContactFlowId in the Connect Customer admin website, on the navigation menu go to Routing, Flows. Choose the flow. On the flow page, under the name of the flow, choose Show additional flow information. The ContactFlowId is the last part of the ARN, shown here in bold: arn:aws:connect:us-west-2:xxxxxxxxxxxx:instance/xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx/contact-flow/846ec553-a005-41c0-8341-xxxxxxxxxxxx
    /// </summary>
    [JsonPropertyName("ContactFlowId")]
    public required string ContactFlowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A custom key-value pair using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows just like any other contact attributes. There can be up to 32,768 UTF-8 bytes across all key-value pairs per contact. Attribute keys can include only alphanumeric, dash, and underscore characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("ParticipantDetails")]
    public required ParticipantDetails ParticipantDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParticipantConfiguration")]
    public ParticipantConfiguration? ParticipantConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialMessage")]
    public ChatMessage? InitialMessage { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The total duration of the newly started chat session. If not specified, the chat session duration defaults to 25 hour. The minimum configurable time is 60 minutes. The maximum configurable time is 10,080 minutes (7 days).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChatDurationInMinutes")]
    public int? ChatDurationInMinutes { get; init; }

    /// <summary>
    /// The supported chat message content types. Supported types are text/plain, text/markdown, application/json, application/vnd.amazonaws.connect.message.interactive, and application/vnd.amazonaws.connect.message.interactive.response. Content types must always contain text/plain. You can then put any other supported type in the list. For example, all the following lists are valid because they contain text/plain: [text/plain, text/markdown, application/json], [text/markdown, text/plain], [text/plain, application/json, application/vnd.amazonaws.connect.message.interactive.response]. The type applicat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedMessagingContentTypes")]
    public IReadOnlyList<string>? SupportedMessagingContentTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentChat")]
    public PersistentChat? PersistentChat { get; init; }

    /// <summary>
    /// The unique identifier for an Connect Customer contact. This identifier is related to the chat starting. You cannot provide data for both RelatedContactId and PersistentChat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows. Attribute keys can include only alphanumeric, -, and _. This field can be used to show channel subtype, such as connect:Guide. The types application/vnd.amazonaws.connect.message.interactive and application/vnd.amazonaws.connect.message.interactive.response must be present in the SupportedMessagingContentTypes field of this API in order to set SegmentAttributes as { "connect:Subtype": {"valueString" : "conn
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The customer's identification number. For example, the CustomerId may be a customer number from your CRM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerId")]
    public string? CustomerId { get; init; }

    /// <summary>
    /// A list of participant types to automatically disconnect when the end customer ends the chat session, allowing them to continue through disconnect flows such as surveys or feedback forms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectOnCustomerExit")]
    public IReadOnlyList<DisconnectOnCustomerExit>? DisconnectOnCustomerExit { get; init; }

    /// <summary>
    /// The types of connection information to return in the response. This parameter is optional. To receive connection information, specify one or both of the following values: CONNECTION_CREDENTIALS: Returns a connection token. WEBSOCKET: Returns a websocket URL. WEBSOCKET and CONNECTION_CREDENTIALS are the values this operation acts on. No other value returns connection information. Request WEBSOCKET to get a URL the participant connects to directly. You do not need to call CreateParticipantConnection for it. Request CONNECTION_CREDENTIALS on its own and the response returns a connection token but
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTypes")]
    public IReadOnlyList<ConnectionType>? ConnectionTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChatStreamingConfiguration")]
    public ChatStreamingConfiguration? ChatStreamingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactChatRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && ContactFlowId.ValueEquals(other.ContactFlowId)
            && Attributes.ValueEquals(other.Attributes)
            && ParticipantDetails.ValueEquals(other.ParticipantDetails)
            && ParticipantConfiguration.ValueEquals(other.ParticipantConfiguration)
            && InitialMessage.ValueEquals(other.InitialMessage)
            && ClientToken.ValueEquals(other.ClientToken)
            && ChatDurationInMinutes.ValueEquals(other.ChatDurationInMinutes)
            && SupportedMessagingContentTypes.ValueEquals(other.SupportedMessagingContentTypes)
            && PersistentChat.ValueEquals(other.PersistentChat)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && CustomerId.ValueEquals(other.CustomerId)
            && DisconnectOnCustomerExit.ValueEquals(other.DisconnectOnCustomerExit)
            && ConnectionTypes.ValueEquals(other.ConnectionTypes)
            && ChatStreamingConfiguration.ValueEquals(other.ChatStreamingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(ContactFlowId);
        hash.AddValue(Attributes);
        hash.AddValue(ParticipantDetails);
        hash.AddValue(ParticipantConfiguration);
        hash.AddValue(InitialMessage);
        hash.AddValue(ClientToken);
        hash.AddValue(ChatDurationInMinutes);
        hash.AddValue(SupportedMessagingContentTypes);
        hash.AddValue(PersistentChat);
        hash.AddValue(RelatedContactId);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(CustomerId);
        hash.AddValue(DisconnectOnCustomerExit);
        hash.AddValue(ConnectionTypes);
        hash.AddValue(ChatStreamingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
