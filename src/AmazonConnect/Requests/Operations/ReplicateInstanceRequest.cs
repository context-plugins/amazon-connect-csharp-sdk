using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ReplicateInstance operation.
/// </summary>
public sealed record ReplicateInstanceRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance. You can provide the InstanceId, or the entire ARN.
    /// </summary>
    public required string InstanceId { get; init; }

    public InstanceReplicateRequest? Body { get; init; }
}
