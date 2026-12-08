using AmazonConnect.Models;

namespace AmazonConnect.Requests.RecommenderFilters;

/// <summary>
/// The inputs of the CreateRecommenderFilter operation.
/// </summary>
public sealed record CreateRecommenderFilterRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the recommender filter. The name must be unique within the domain.
    /// </summary>
    public required string RecommenderFilterName { get; init; }

    public DomainsRecommenderFiltersRequest? Body { get; init; }
}
