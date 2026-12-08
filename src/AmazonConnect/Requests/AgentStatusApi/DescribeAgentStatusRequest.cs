namespace AmazonConnect.Requests.AgentStatusApi;

/// <summary>
/// The inputs of the DescribeAgentStatus operation.
/// </summary>
public sealed record DescribeAgentStatusRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the agent status.
    /// </summary>
    public required string AgentStatusId { get; init; }
}
