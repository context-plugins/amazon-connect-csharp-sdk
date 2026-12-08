namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListSegmentSubscriptionEvents operation.
/// </summary>
public sealed record ListSegmentSubscriptionEventsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    /// <summary>
    /// The maximum number of events to return per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from the previous call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
