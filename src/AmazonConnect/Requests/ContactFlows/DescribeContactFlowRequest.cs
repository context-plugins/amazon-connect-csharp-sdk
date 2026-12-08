namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the DescribeContactFlow operation.
/// </summary>
public sealed record DescribeContactFlowRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }
}
