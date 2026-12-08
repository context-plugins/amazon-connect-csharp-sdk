namespace AmazonConnect.Requests.Recommenders;

/// <summary>
/// The inputs of the ListRecommenders operation.
/// </summary>
public sealed record ListRecommendersRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of recommenders to return in the response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token received from a previous ListRecommenders call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
