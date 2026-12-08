using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchRecommendations operation.
/// </summary>
public sealed record SearchRecommendationsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsRecommendationsRequest? Body { get; init; }
}
