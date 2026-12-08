using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the BatchDisassociateAnalyticsDataSet operation.
/// </summary>
public sealed record BatchDisassociateAnalyticsDataSetRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AnalyticsDataInstanceAssociationsRequestBatchDisassociateAnalyticsDataSet? Body { get; init; }
}
