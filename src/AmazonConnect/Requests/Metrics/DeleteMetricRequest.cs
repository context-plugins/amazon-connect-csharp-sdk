namespace AmazonConnect.Requests.Metrics;

/// <summary>
/// The inputs of the DeleteMetric operation.
/// </summary>
public sealed record DeleteMetricRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the metric to delete.
    /// </summary>
    public required string MetricId { get; init; }
}
