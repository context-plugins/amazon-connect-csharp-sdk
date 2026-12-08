namespace AmazonConnect.Requests.Users;

/// <summary>
/// The inputs of the DisassociateTrafficDistributionGroupUser operation.
/// </summary>
public sealed record DisassociateTrafficDistributionGroupUserRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN of the traffic distribution group.
    /// </summary>
    public required string TrafficDistributionGroupId { get; init; }

    /// <summary>
    /// The identifier for the user. This can be the ID or the ARN of the user.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
