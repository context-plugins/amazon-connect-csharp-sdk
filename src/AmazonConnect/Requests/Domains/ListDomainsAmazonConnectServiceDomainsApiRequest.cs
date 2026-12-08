using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Domains;

/// <summary>
/// The inputs of the ListDomainsAmazonConnectServiceDomainsApi operation.
/// </summary>
public sealed record ListDomainsAmazonConnectServiceDomainsApiRequest
{
    public required XAmzTargetListDomains XAmzTarget { get; init; }
}
