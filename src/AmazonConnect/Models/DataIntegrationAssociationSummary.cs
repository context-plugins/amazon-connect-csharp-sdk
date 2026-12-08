using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataIntegrationAssociationSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the DataIntegration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataIntegrationAssociationArn")]
    public string? DataIntegrationAssociationArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataIntegrationArn")]
    public string? DataIntegrationArn { get; init; }

    /// <summary>
    /// The identifier for the client that is associated with the DataIntegration association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The URI of the data destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationURI")]
    public string? DestinationUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastExecutionStatus")]
    public LastExecutionStatus? LastExecutionStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionConfiguration")]
    public ExecutionConfiguration? ExecutionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
