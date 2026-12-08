using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record QueuesRequest
{
    /// <summary>
    /// The name of the queue.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundCallerConfig")]
    public OutboundCallerConfig? OutboundCallerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundEmailConfig")]
    public OutboundEmailConfig? OutboundEmailConfig { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    [JsonPropertyName("HoursOfOperationId")]
    public required string HoursOfOperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of contacts that can be in the queue before it is considered full.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxContacts")]
    public int? MaxContacts { get; init; }

    /// <summary>
    /// The quick connects available to agents who are working the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuickConnectIds")]
    public IReadOnlyList<string>? QuickConnectIds { get; init; }

    /// <summary>
    /// Configuration list containing the email addresses to associate with the queue during creation. Each configuration specifies an email address ID that agents can select when handling email contacts in this queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddressesConfig")]
    public IReadOnlyList<EmailAddressConfig>? EmailAddressesConfig { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueuesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && OutboundCallerConfig.ValueEquals(other.OutboundCallerConfig)
            && OutboundEmailConfig.ValueEquals(other.OutboundEmailConfig)
            && HoursOfOperationId.ValueEquals(other.HoursOfOperationId)
            && MaxContacts.ValueEquals(other.MaxContacts)
            && QuickConnectIds.ValueEquals(other.QuickConnectIds)
            && EmailAddressesConfig.ValueEquals(other.EmailAddressesConfig)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(OutboundCallerConfig);
        hash.AddValue(OutboundEmailConfig);
        hash.AddValue(HoursOfOperationId);
        hash.AddValue(MaxContacts);
        hash.AddValue(QuickConnectIds);
        hash.AddValue(EmailAddressesConfig);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
