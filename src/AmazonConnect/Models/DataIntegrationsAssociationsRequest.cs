using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataIntegrationsAssociationsRequest
{
    /// <summary>
    /// The identifier for the client that is associated with the DataIntegration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ObjectConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The URI of the data destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationURI")]
    public string? DestinationUri { get; init; }

    /// <summary>
    /// The mapping of metadata to be extracted from the data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAssociationMetadata")]
    public IReadOnlyDictionary<string, string>? ClientAssociationMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionConfiguration")]
    public ExecutionConfiguration? ExecutionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataIntegrationsAssociationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && ObjectConfiguration.ValueEquals(other.ObjectConfiguration)
            && DestinationUri.ValueEquals(other.DestinationUri)
            && ClientAssociationMetadata.ValueEquals(other.ClientAssociationMetadata)
            && ClientToken.ValueEquals(other.ClientToken)
            && ExecutionConfiguration.ValueEquals(other.ExecutionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(ObjectConfiguration);
        hash.AddValue(DestinationUri);
        hash.AddValue(ClientAssociationMetadata);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
