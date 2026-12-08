using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the DeleteDomainAmazonConnectServiceDomainApiPost operation.
/// </summary>
public sealed record DeleteDomainAmazonConnectServiceDomainApiPostRequest
{
    public required XAmzTargetDeleteDomain XAmzTarget { get; init; }
}
