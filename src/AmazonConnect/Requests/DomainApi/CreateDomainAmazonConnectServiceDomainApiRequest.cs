using AmazonConnect.Models;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the CreateDomainAmazonConnectServiceDomainApi operation.
/// </summary>
public sealed record CreateDomainAmazonConnectServiceDomainApiRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsRequestCreateDomain? Body { get; init; }
}
