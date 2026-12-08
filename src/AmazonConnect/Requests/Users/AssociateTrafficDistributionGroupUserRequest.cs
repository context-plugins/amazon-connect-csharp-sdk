using AmazonConnect.Models;

namespace AmazonConnect.Requests.Users;

/// <summary>
/// The inputs of the AssociateTrafficDistributionGroupUser operation.
/// </summary>
public sealed record AssociateTrafficDistributionGroupUserRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN of the traffic distribution group.
    /// </summary>
    public required string TrafficDistributionGroupId { get; init; }

    public TrafficDistributionGroupUserRequest? Body { get; init; }
}
