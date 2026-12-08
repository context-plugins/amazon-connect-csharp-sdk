using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the ListDomainsAmazonConnectServiceDomainApi operation.
/// </summary>
public sealed record ListDomainsAmazonConnectServiceDomainApiRequest
{
    public required XAmzTargetListDomains XAmzTarget { get; init; }
}
