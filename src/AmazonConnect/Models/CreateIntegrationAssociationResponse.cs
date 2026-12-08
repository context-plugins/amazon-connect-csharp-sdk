using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateIntegrationAssociationResponse
{
    /// <summary>
    /// The identifier for the integration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationAssociationId")]
    public string? IntegrationAssociationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationAssociationArn")]
    public string? IntegrationAssociationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
