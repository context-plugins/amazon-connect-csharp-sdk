using AmazonConnect.Models;

namespace AmazonConnect.Requests.RoutingProfiles;

/// <summary>
/// The inputs of the UpdateUserRoutingProfile operation.
/// </summary>
public sealed record UpdateUserRoutingProfileRequest
{
    /// <summary>
    /// The identifier of the user account.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public UsersRoutingProfileRequest? Body { get; init; }
}
