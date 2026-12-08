namespace AmazonConnect.Requests.Metrics;

/// <summary>
/// The inputs of the DescribeMetric operation.
/// </summary>
public sealed record DescribeMetricRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the metric to describe. Adding the $SAVED qualifier will describe the saved version of the metric. Adding $LATEST or omitting a qualifier will describe the published version.
    /// </summary>
    public required string MetricId { get; init; }
}
