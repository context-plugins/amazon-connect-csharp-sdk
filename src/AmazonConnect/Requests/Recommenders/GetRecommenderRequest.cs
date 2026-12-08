namespace AmazonConnect.Requests.Recommenders;

/// <summary>
/// The inputs of the GetRecommender operation.
/// </summary>
public sealed record GetRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender.
    /// </summary>
    public required string RecommenderName { get; init; }

    /// <summary>
    /// The number of training metrics to retrieve for the recommender.
    /// </summary>
    public int? TrainingMetricsCount { get; init; }
}
