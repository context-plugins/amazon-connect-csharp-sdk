using AmazonConnect.Models;

namespace AmazonConnect.Requests.SegmentStreams;

/// <summary>
/// The inputs of the AssociateStreamForSegments operation.
/// </summary>
public sealed record AssociateStreamForSegmentsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsSegmentStreamsRequest? Body { get; init; }
}
