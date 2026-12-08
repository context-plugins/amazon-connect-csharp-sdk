using AmazonConnect.Models;

namespace AmazonConnect.Requests.ExtractionDefinitions;

/// <summary>
/// The inputs of the UpdateExtractionDefinition operation.
/// </summary>
public sealed record UpdateExtractionDefinitionRequest
{
    /// <summary>
    /// The identifier of the extraction definition to update.
    /// </summary>
    public required string ExtractionDefinitionId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ExtractionDefinitionsRequestUpdateExtractionDefinition? Body { get; init; }
}
