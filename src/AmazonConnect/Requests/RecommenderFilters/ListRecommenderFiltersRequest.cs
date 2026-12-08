namespace AmazonConnect.Requests.RecommenderFilters;

/// <summary>
/// The inputs of the ListRecommenderFilters operation.
/// </summary>
public sealed record ListRecommenderFiltersRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The maximum number of recommender filters to return in the response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token received from a previous ListRecommenderFilters call to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
