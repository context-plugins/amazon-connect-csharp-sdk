using AmazonConnect.Models;

namespace AmazonConnect.Requests.Recommenders;

/// <summary>
/// The inputs of the UpdateRecommender operation.
/// </summary>
public sealed record UpdateRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender to update.
    /// </summary>
    public required string RecommenderName { get; init; }

    public DomainsRecommendersRequestUpdateRecommender? Body { get; init; }
}
