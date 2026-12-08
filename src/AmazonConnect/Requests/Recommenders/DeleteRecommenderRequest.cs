namespace AmazonConnect.Requests.Recommenders;

/// <summary>
/// The inputs of the DeleteRecommender operation.
/// </summary>
public sealed record DeleteRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The recommender name.
    /// </summary>
    public required string RecommenderName { get; init; }
}
