using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRoutingProfileDefaultOutboundQueue operation.
/// </summary>
public sealed record UpdateRoutingProfileDefaultOutboundQueueRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the routing profile.
    /// </summary>
    public required string RoutingProfileId { get; init; }

    public RoutingProfilesDefaultOutboundQueueRequest? Body { get; init; }
}
