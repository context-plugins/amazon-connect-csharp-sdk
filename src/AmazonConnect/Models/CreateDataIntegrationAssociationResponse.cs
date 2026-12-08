using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateDataIntegrationAssociationResponse
{
    /// <summary>
    /// A unique identifier. for the DataIntegrationAssociation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataIntegrationAssociationId")]
    public string? DataIntegrationAssociationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataIntegrationArn")]
    public string? DataIntegrationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
