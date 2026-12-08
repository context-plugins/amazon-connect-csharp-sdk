namespace AmazonConnect.Requests.TrafficDistributionGroupApi;

/// <summary>
/// The inputs of the DeleteTrafficDistributionGroup operation.
/// </summary>
public sealed record DeleteTrafficDistributionGroupRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN of the traffic distribution group.
    /// </summary>
    public required string TrafficDistributionGroupId { get; init; }
}
