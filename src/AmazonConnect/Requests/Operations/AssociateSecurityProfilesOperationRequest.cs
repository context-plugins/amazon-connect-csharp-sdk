using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateSecurityProfiles operation.
/// </summary>
public sealed record AssociateSecurityProfilesOperationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AssociateSecurityProfilesRequest? Body { get; init; }
}
