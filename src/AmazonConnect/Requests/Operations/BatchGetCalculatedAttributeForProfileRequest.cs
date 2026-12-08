using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetCalculatedAttributeForProfile operation.
/// </summary>
public sealed record BatchGetCalculatedAttributeForProfileRequest
{
    /// <summary>
    /// The unique name of the calculated attribute.
    /// </summary>
    public required string CalculatedAttributeName { get; init; }

    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsCalculatedAttributesBatchGetForProfilesRequest? Body { get; init; }
}
