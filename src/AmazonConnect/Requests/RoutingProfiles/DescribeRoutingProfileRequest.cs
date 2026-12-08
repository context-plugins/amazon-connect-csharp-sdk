namespace AmazonConnect.Requests.RoutingProfiles;

/// <summary>
/// The inputs of the DescribeRoutingProfile operation.
/// </summary>
public sealed record DescribeRoutingProfileRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the routing profile.
    /// </summary>
    public required string RoutingProfileId { get; init; }
}
