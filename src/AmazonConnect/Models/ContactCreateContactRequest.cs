using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactCreateContactRequest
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
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

    /// <summary>
    /// A custom key-value pair using an attribute map. The attributes are standard Connect Customer attributes, and can be accessed in flows just like any other contact attributes. There can be up to 32,768 UTF-8 bytes across all key-value pairs per contact. Attribute keys can include only alphanumeric, dash, and underscore characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A formatted URL that is shown to an agent in the Contact Control Panel (CCP). Tasks can have the following reference types at the time of creation: URL | NUMBER | STRING | DATE | EMAIL | ATTACHMENT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("References")]
    public IReadOnlyDictionary<string, Reference>? References
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The channel for the contact. The CHAT channel is not supported. The following information is incorrect. We're working to correct it.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required ChannelContactCreateContactRequest Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates how the contact was initiated. CreateContact only supports the following initiation methods. Valid values by channel are: For VOICE: TRANSFER and the subtype connect:ExternalAudio For EMAIL: OUTBOUND | AGENT_REPLY | FLOW For TASK: API The other channels listed below are incorrect. We're working to correct this information.
    /// </summary>
    [JsonPropertyName("InitiationMethod")]
    public required InitiationMethodContactCreateContactRequest InitiationMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of minutes the contact will be active for before expiring
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiryDurationInMinutes")]
    public int? ExpiryDurationInMinutes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserInfo")]
    public UserInfo? UserInfo { get; init; }

    /// <summary>
    /// Initial state of the contact when it's created. Only TASK channel contacts can be initiated with COMPLETED state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiateAs")]
    public InitiateAs? InitiateAs { get; init; }

    /// <summary>
    /// The name of a the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments (unique contact ID) using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows. Attribute keys can include only alphanumeric, -, and _. This field can be used to set Segment Contact Expiry as a duration in minutes. To set contact expiry, a ValueMap must be specified containing the integer number of minutes the contact will be active for before expiring, with SegmentAttributes like { "connect:ContactExpiry": {"ValueMap" : { "ExpiryDuration": { "ValueInteger": 135}}}}
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ID of the previous contact when creating a transfer contact. This value can be provided only for external audio contacts. For more information, see Integrate Connect Customer Contact Lens with external voice systems in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousContactId")]
    public string? PreviousContactId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactCreateContactRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && ClientToken.ValueEquals(other.ClientToken)
            && RelatedContactId.ValueEquals(other.RelatedContactId)
            && Attributes.ValueEquals(other.Attributes)
            && References.ValueEquals(other.References)
            && Channel.ValueEquals(other.Channel)
            && InitiationMethod.ValueEquals(other.InitiationMethod)
            && ExpiryDurationInMinutes.ValueEquals(other.ExpiryDurationInMinutes)
            && UserInfo.ValueEquals(other.UserInfo)
            && InitiateAs.ValueEquals(other.InitiateAs)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && PreviousContactId.ValueEquals(other.PreviousContactId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(ClientToken);
        hash.AddValue(RelatedContactId);
        hash.AddValue(Attributes);
        hash.AddValue(References);
        hash.AddValue(Channel);
        hash.AddValue(InitiationMethod);
        hash.AddValue(ExpiryDurationInMinutes);
        hash.AddValue(UserInfo);
        hash.AddValue(InitiateAs);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(PreviousContactId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
