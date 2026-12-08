using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateSecurityProfiles operation.
/// </summary>
public sealed record DisassociateSecurityProfilesOperationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public DisassociateSecurityProfilesRequest? Body { get; init; }
}
