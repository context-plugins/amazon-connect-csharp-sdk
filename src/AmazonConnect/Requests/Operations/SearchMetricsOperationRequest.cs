using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchMetrics operation.
/// </summary>
public sealed record SearchMetricsOperationRequest
{
    public SearchMetricsRequest? Body { get; init; }
}
