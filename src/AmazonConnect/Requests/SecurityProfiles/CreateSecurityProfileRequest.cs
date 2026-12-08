using AmazonConnect.Models;

namespace AmazonConnect.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the CreateSecurityProfile operation.
/// </summary>
public sealed record CreateSecurityProfileRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public SecurityProfilesRequest? Body { get; init; }
}
