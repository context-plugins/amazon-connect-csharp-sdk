using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the DescribeDomain operation.
/// </summary>
public sealed record DescribeDomainOperationRequest
{
    public required XAmzTargetDescribeDomain XAmzTarget { get; init; }
}
