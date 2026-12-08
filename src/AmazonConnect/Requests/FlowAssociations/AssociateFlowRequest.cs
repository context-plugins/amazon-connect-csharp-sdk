using AmazonConnect.Models;

namespace AmazonConnect.Requests.FlowAssociations;

/// <summary>
/// The inputs of the AssociateFlow operation.
/// </summary>
public sealed record AssociateFlowRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public FlowAssociationsRequest? Body { get; init; }
}
