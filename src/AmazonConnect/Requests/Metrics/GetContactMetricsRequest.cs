using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metrics;

/// <summary>
/// The inputs of the GetContactMetrics operation.
/// </summary>
public sealed record GetContactMetricsRequest
{
    public MetricsContactRequest? Body { get; init; }
}
