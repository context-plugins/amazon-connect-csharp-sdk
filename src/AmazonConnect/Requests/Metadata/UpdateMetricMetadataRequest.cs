using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metadata;

/// <summary>
/// The inputs of the UpdateMetricMetadata operation.
/// </summary>
public sealed record UpdateMetricMetadataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the metric to update. Adding the $SAVED qualifier will update the saved version of the metric. Adding $LATEST or omitting a qualifier will update the published version.
    /// </summary>
    public required string MetricId { get; init; }

    public MetricsDefinitionsMetadataRequest? Body { get; init; }
}
