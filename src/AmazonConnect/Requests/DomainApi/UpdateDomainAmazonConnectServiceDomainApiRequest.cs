using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the UpdateDomainAmazonConnectServiceDomainApi operation.
/// </summary>
public sealed record UpdateDomainAmazonConnectServiceDomainApiRequest
{
    public required XAmzTargetUpdateDomain XAmzTarget { get; init; }
}
