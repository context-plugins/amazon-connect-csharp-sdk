namespace AmazonConnect.Requests.SegmentStreams;

/// <summary>
/// The inputs of the DisassociateStreamForSegments operation.
/// </summary>
public sealed record DisassociateStreamForSegmentsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
