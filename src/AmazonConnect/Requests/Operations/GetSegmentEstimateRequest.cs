namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetSegmentEstimate operation.
/// </summary>
public sealed record GetSegmentEstimateRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The query Id passed by a previous CreateSegmentEstimate operation.
    /// </summary>
    public required string EstimateId { get; init; }
}
