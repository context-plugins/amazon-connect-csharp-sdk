namespace AmazonConnect.Requests.Users;

/// <summary>
/// The inputs of the ListTrafficDistributionGroupUsers operation.
/// </summary>
public sealed record ListTrafficDistributionGroupUsersRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN if the API is being called in the Region where the traffic distribution group was created. The ARN must be provided if the call is from the replicated Region.
    /// </summary>
    public required string TrafficDistributionGroupId { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
