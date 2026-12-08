namespace AmazonConnect.Requests.TrafficDistributionGroupApi;

/// <summary>
/// The inputs of the DescribeTrafficDistributionGroup operation.
/// </summary>
public sealed record DescribeTrafficDistributionGroupRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN if the API is being called in the Region where the traffic distribution group was created. The ARN must be provided if the call is from the replicated Region.
    /// </summary>
    public required string TrafficDistributionGroupId { get; init; }
}
