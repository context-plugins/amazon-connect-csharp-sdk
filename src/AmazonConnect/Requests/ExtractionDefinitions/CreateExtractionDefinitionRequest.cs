using AmazonConnect.Models;

namespace AmazonConnect.Requests.ExtractionDefinitions;

/// <summary>
/// The inputs of the CreateExtractionDefinition operation.
/// </summary>
public sealed record CreateExtractionDefinitionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ExtractionDefinitionsRequest? Body { get; init; }
}
