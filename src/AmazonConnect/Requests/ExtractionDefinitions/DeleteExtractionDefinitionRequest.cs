namespace AmazonConnect.Requests.ExtractionDefinitions;

/// <summary>
/// The inputs of the DeleteExtractionDefinition operation.
/// </summary>
public sealed record DeleteExtractionDefinitionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the extraction definition to delete.
    /// </summary>
    public required string ExtractionDefinitionId { get; init; }
}
