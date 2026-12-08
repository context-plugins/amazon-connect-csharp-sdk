using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactDataRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemEndpoint")]
    public Endpoint? SystemEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerEndpoint")]
    public Endpoint? CustomerEndpoint { get; init; }

    /// <summary>
    /// Identifier to uniquely identify individual requests in the batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestIdentifier")]
    public string? RequestIdentifier { get; init; }

    /// <summary>
    /// The identifier of the queue associated with the Connect Customer instance in which contacts that are created will be queued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueId")]
    public string? QueueId { get; init; }

    /// <summary>
    /// List of attributes to be stored in a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Campaign")]
    public Campaign? Campaign { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundStrategy")]
    public OutboundStrategy? OutboundStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactDataRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SystemEndpoint.ValueEquals(other.SystemEndpoint)
            && CustomerEndpoint.ValueEquals(other.CustomerEndpoint)
            && RequestIdentifier.ValueEquals(other.RequestIdentifier)
            && QueueId.ValueEquals(other.QueueId)
            && Attributes.ValueEquals(other.Attributes)
            && Campaign.ValueEquals(other.Campaign)
            && OutboundStrategy.ValueEquals(other.OutboundStrategy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SystemEndpoint);
        hash.AddValue(CustomerEndpoint);
        hash.AddValue(RequestIdentifier);
        hash.AddValue(QueueId);
        hash.AddValue(Attributes);
        hash.AddValue(Campaign);
        hash.AddValue(OutboundStrategy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
