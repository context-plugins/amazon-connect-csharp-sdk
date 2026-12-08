using AmazonConnect.Models;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the CreateDomain operation.
/// </summary>
public sealed record CreateDomainOperationRequest
{
    public DomainsRequest? Body { get; init; }
}
