using AmazonConnect.Models;

namespace AmazonConnect.Requests.Users;

/// <summary>
/// The inputs of the UpdateUserRoutingProfile2 operation.
/// </summary>
public sealed record UpdateUserRoutingProfile2Request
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
