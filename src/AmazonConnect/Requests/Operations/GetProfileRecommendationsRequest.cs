using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetProfileRecommendations operation.
/// </summary>
public sealed record GetProfileRecommendationsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the profile for which to retrieve recommendations.
    /// </summary>
    public required string ProfileId { get; init; }

    public DomainsProfilesRecommendationsRequest? Body { get; init; }
}
