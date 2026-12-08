namespace AmazonConnect.Requests.Stop;

/// <summary>
/// The inputs of the StopRecommender operation.
/// </summary>
public sealed record StopRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender to stop.
    /// </summary>
    public required string RecommenderName { get; init; }
}
