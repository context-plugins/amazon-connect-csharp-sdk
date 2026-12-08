using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListRealtimeContactAnalysisSegments operation.
/// </summary>
public sealed record ListRealtimeContactAnalysisSegmentsRequest
{
    public RealtimeContactAnalysisAnalysisSegmentsRequest? Body { get; init; }
}
