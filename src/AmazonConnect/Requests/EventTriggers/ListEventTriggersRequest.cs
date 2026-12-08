namespace AmazonConnect.Requests.EventTriggers;

/// <summary>
/// The inputs of the ListEventTriggers operation.
/// </summary>
public sealed record ListEventTriggersRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The pagination token to use with ListEventTriggers.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
