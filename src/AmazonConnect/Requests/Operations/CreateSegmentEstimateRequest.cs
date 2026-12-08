using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the CreateSegmentEstimate operation.
/// </summary>
public sealed record CreateSegmentEstimateRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsSegmentEstimatesRequest? Body { get; init; }
}
