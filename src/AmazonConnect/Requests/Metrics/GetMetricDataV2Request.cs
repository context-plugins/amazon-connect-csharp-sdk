using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metrics;

/// <summary>
/// The inputs of the GetMetricDataV2 operation.
/// </summary>
public sealed record GetMetricDataV2Request
{
    public MetricsDataRequest? Body { get; init; }
}
