namespace AmazonConnect.Requests.TrafficDistributionGroupApi;

/// <summary>
/// The inputs of the ListTrafficDistributionGroups2 operation.
/// </summary>
public sealed record ListTrafficDistributionGroups2Request
{
    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public string? InstanceId { get; init; }
}
