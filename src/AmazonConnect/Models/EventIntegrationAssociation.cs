using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EventIntegrationAssociation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the event integration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventIntegrationAssociationArn")]
    public string? EventIntegrationAssociationArn { get; init; }

    /// <summary>
    /// The identifier for the event integration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventIntegrationAssociationId")]
    public string? EventIntegrationAssociationId { get; init; }

    /// <summary>
    /// The name of the event integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventIntegrationName")]
    public string? EventIntegrationName { get; init; }

    /// <summary>
    /// The identifier for the client that is associated with the event integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The name of the EventBridge rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBridgeRuleName")]
    public string? EventBridgeRuleName { get; init; }

    /// <summary>
    /// The metadata associated with the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAssociationMetadata")]
    public IReadOnlyDictionary<string, string>? ClientAssociationMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventIntegrationAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventIntegrationAssociationArn.ValueEquals(other.EventIntegrationAssociationArn)
            && EventIntegrationAssociationId.ValueEquals(other.EventIntegrationAssociationId)
            && EventIntegrationName.ValueEquals(other.EventIntegrationName)
            && ClientId.ValueEquals(other.ClientId)
            && EventBridgeRuleName.ValueEquals(other.EventBridgeRuleName)
            && ClientAssociationMetadata.ValueEquals(other.ClientAssociationMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventIntegrationAssociationArn);
        hash.AddValue(EventIntegrationAssociationId);
        hash.AddValue(EventIntegrationName);
        hash.AddValue(ClientId);
        hash.AddValue(EventBridgeRuleName);
        hash.AddValue(ClientAssociationMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
