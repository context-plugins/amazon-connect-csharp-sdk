using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactsRequest
{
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
    /// Well-formed data on contact, shown to agents on Contact Control Panel (CCP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("References")]
    public IReadOnlyDictionary<string, Reference>? References
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A set of system defined key-value pairs stored on individual contact segments (unique contact ID) using an attribute map. The attributes are standard Connect Customer attributes. They can be accessed in flows. Attribute keys can include only alphanumeric, -, and _. This field can be used to show channel subtype, such as connect:Guide. Contact Expiry, and user-defined attributes (String - String) that are defined in predefined attributes, can be updated by using the UpdateContact API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentAttributes")]
    public IReadOnlyDictionary<string, SegmentAttributeValue>? SegmentAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueInfo")]
    public QueueInfoInput? QueueInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserInfo")]
    public UserInfo? UserInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerEndpoint")]
    public Endpoint? CustomerEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemEndpoint")]
    public Endpoint? SystemEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalRecipients")]
    public NullableAdditionalRecipients? AdditionalRecipients { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && References.ValueEquals(other.References)
            && SegmentAttributes.ValueEquals(other.SegmentAttributes)
            && QueueInfo.ValueEquals(other.QueueInfo)
            && UserInfo.ValueEquals(other.UserInfo)
            && CustomerEndpoint.ValueEquals(other.CustomerEndpoint)
            && SystemEndpoint.ValueEquals(other.SystemEndpoint)
            && AdditionalRecipients.ValueEquals(other.AdditionalRecipients)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(References);
        hash.AddValue(SegmentAttributes);
        hash.AddValue(QueueInfo);
        hash.AddValue(UserInfo);
        hash.AddValue(CustomerEndpoint);
        hash.AddValue(SystemEndpoint);
        hash.AddValue(AdditionalRecipients);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
