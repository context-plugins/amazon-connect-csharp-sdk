using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record IntegrationAssociationSummary
{
    /// <summary>
    /// The identifier for the AppIntegration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationAssociationId")]
    public string? IntegrationAssociationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the AppIntegration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationAssociationArn")]
    public string? IntegrationAssociationArn { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The integration type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationType")]
    public IntegrationType? IntegrationType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the AppIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegrationArn")]
    public string? IntegrationArn { get; init; }

    /// <summary>
    /// The URL for the external application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationUrl")]
    public string? SourceApplicationUrl { get; init; }

    /// <summary>
    /// The user-provided, friendly name for the external application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationName")]
    public string? SourceApplicationName { get; init; }

    /// <summary>
    /// The name of the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public SourceTypeAmazonConnectServiceIntegrationAssociationsApi? SourceType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
