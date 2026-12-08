using AmazonConnect.Models;

namespace AmazonConnect.Requests.Association;

/// <summary>
/// The inputs of the DisassociateAnalyticsDataSet operation.
/// </summary>
public sealed record DisassociateAnalyticsDataSetRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public AnalyticsDataInstanceAssociationRequestDisassociateAnalyticsDataSet? Body { get; init; }
}
