using AmazonConnect.Models;

namespace AmazonConnect.Requests.RoutingProfiles;

/// <summary>
/// The inputs of the CreateRoutingProfile operation.
/// </summary>
public sealed record CreateRoutingProfileRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public RoutingProfilesRequest? Body { get; init; }
}
