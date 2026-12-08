using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metrics;

/// <summary>
/// The inputs of the GetMetricData operation.
/// </summary>
public sealed record GetMetricDataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public MetricsHistoricalRequest? Body { get; init; }
}
