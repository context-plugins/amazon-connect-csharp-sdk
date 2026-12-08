namespace AmazonConnect.Requests.Start;

/// <summary>
/// The inputs of the StartRecommender operation.
/// </summary>
public sealed record StartRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender to start.
    /// </summary>
    public required string RecommenderName { get; init; }
}
