namespace AmazonConnect.Requests.RecommenderFilters;

/// <summary>
/// The inputs of the GetRecommenderFilter operation.
/// </summary>
public sealed record GetRecommenderFilterRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender filter to retrieve.
    /// </summary>
    public required string RecommenderFilterName { get; init; }
}
