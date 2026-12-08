using AmazonConnect.Models;

namespace AmazonConnect.Requests.AgentStatusApi;

/// <summary>
/// The inputs of the UpdateAgentStatus operation.
/// </summary>
public sealed record UpdateAgentStatusRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the agent status.
    /// </summary>
    public required string AgentStatusId { get; init; }

    public AgentStatusRequestUpdateAgentStatus? Body { get; init; }
}
