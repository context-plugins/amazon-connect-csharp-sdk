using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the CreateDomainAmazonConnectServiceDomainApiVariantAthcqd operation.
/// </summary>
public sealed record CreateDomainAmazonConnectServiceDomainApiVariantAthcqdRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
