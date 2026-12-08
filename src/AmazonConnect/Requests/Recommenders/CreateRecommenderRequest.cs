using AmazonConnect.Models;

namespace AmazonConnect.Requests.Recommenders;

/// <summary>
/// The inputs of the CreateRecommender operation.
/// </summary>
public sealed record CreateRecommenderRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender.
    /// </summary>
    public required string RecommenderName { get; init; }

    public DomainsRecommendersRequest? Body { get; init; }
}
