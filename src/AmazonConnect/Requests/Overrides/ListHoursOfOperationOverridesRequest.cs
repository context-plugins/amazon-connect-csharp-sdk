namespace AmazonConnect.Requests.Overrides;

/// <summary>
/// The inputs of the ListHoursOfOperationOverrides operation.
/// </summary>
public sealed record ListHoursOfOperationOverridesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    public required string HoursOfOperationId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
