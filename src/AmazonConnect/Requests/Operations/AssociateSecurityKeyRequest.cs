using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateSecurityKey operation.
/// </summary>
public sealed record AssociateSecurityKeyRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public InstanceSecurityKeyRequest? Body { get; init; }
}
