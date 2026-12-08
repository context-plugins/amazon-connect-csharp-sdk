using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the CreateSegmentSnapshot operation.
/// </summary>
public sealed record CreateSegmentSnapshotRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the segment definition used in this snapshot request.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    public DomainsSegmentsSnapshotsRequest? Body { get; init; }
}
