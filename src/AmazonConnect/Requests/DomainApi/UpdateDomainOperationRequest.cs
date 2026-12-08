using AmazonConnect.Models;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the UpdateDomain operation.
/// </summary>
public sealed record UpdateDomainOperationRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsRequestUpdateDomain? Body { get; init; }
}
