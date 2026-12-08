namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the ListDataIntegrationAssociations operation.
/// </summary>
public sealed record ListDataIntegrationAssociationsRequest
{
    /// <summary>
    /// A unique identifier for the DataIntegration.
    /// </summary>
    public required string DataIntegrationIdentifier { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
