namespace AmazonConnect.Requests.Dataintegrations;

/// <summary>
/// The inputs of the ListDataIntegrations operation.
/// </summary>
public sealed record ListDataIntegrationsRequest
{
    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
