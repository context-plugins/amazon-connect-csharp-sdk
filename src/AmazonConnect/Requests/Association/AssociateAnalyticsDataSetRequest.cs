using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the AssociateAnalyticsDataSet operation.
/// </summary>
public sealed record AssociateAnalyticsDataSetRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AnalyticsDataInstanceAssociationRequest? Body { get; init; }
}
