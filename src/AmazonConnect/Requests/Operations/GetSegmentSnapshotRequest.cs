namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetSegmentSnapshot operation.
/// </summary>
public sealed record GetSegmentSnapshotRequest
{
    /// <summary>
    /// The unique identifier of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the segment definition.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    /// <summary>
    /// The unique identifier of the segment snapshot.
    /// </summary>
    public required string SnapshotId { get; init; }
}
