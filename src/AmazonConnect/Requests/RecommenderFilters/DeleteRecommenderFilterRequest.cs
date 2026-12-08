namespace AmazonConnect.Requests.RecommenderFilters;

/// <summary>
/// The inputs of the DeleteRecommenderFilter operation.
/// </summary>
public sealed record DeleteRecommenderFilterRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender filter to delete.
    /// </summary>
    public required string RecommenderFilterName { get; init; }
}
