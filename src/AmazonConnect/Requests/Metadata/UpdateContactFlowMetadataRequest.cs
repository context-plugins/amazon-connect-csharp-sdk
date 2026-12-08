using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metadata;

/// <summary>
/// The inputs of the UpdateContactFlowMetadata operation.
/// </summary>
public sealed record UpdateContactFlowMetadataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }

    public ContactFlowsMetadataRequest? Body { get; init; }
}
