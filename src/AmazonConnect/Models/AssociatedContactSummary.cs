using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AssociatedContactSummary
{
    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactArn")]
    public string? ContactArn { get; init; }

    /// <summary>
    /// The date and time this contact was initiated, in UTC time.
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
    /// The contactId that is related to this contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedContactId")]
    public string? RelatedContactId { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
