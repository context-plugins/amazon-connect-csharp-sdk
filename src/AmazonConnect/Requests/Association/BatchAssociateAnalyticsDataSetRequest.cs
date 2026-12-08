using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the BatchAssociateAnalyticsDataSet operation.
/// </summary>
public sealed record BatchAssociateAnalyticsDataSetRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AnalyticsDataInstanceAssociationsRequest? Body { get; init; }
}
