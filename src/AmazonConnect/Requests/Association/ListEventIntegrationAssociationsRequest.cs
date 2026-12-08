namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the ListEventIntegrationAssociations operation.
/// </summary>
public sealed record ListEventIntegrationAssociationsRequest
{
    /// <summary>
    /// The name of the event integration.
    /// </summary>
    public required string EventIntegrationName { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
