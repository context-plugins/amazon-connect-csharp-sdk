using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataIntegrationsAssociationsRequestUpdateDataIntegrationAssociation
{
    [JsonPropertyName("ExecutionConfiguration")]
    public required ExecutionConfiguration ExecutionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
