using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchAllRelatedItems operation.
/// </summary>
public sealed record SearchAllRelatedItemsRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsRelatedItemsSearchRequest? Body { get; init; }
}
