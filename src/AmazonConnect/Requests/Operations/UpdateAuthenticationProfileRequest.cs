using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAuthenticationProfile operation.
/// </summary>
public sealed record UpdateAuthenticationProfileRequest
{
    /// <summary>
    /// A unique identifier for the authentication profile.
    /// </summary>
    public required string AuthenticationProfileId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AuthenticationProfilesRequest? Body { get; init; }
}
