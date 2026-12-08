namespace AmazonConnect.Requests.SegmentStreams;

/// <summary>
/// The inputs of the GetStreamForSegments operation.
/// </summary>
public sealed record GetStreamForSegmentsRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
