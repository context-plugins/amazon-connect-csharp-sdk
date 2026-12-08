namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCrossRegionRouting operation.
/// </summary>
public sealed record GetCrossRegionRoutingRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
