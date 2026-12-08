using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListCasesForContact operation.
/// </summary>
public sealed record ListCasesForContactRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsListCasesForContactRequest? Body { get; init; }
}
