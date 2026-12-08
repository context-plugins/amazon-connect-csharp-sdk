namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the DeleteContactFlow operation.
/// </summary>
public sealed record DeleteContactFlowRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }
}
