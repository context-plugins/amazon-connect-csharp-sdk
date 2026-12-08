namespace AmazonConnect.Requests.ExtractionDefinitions;

/// <summary>
/// The inputs of the DescribeExtractionDefinition operation.
/// </summary>
public sealed record DescribeExtractionDefinitionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the extraction definition to describe.
    /// </summary>
    public required string ExtractionDefinitionId { get; init; }
}
